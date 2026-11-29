using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Simple, game-ready battle AI for an NPC soldier in this VR museum project.
///
/// Responsibilities:
///   - Detect targets inside a detection radius + field-of-view, confirmed by a
///     line-of-sight raycast (walls block sight).
///   - Drive a small state machine: Idle -> Chase / TakeCover / Attack -> Dead.
///   - Move with a NavMeshAgent (bake a NavMesh for the room).
///   - Shoot with a raycast. Damage is applied ONLY to objects that have an
///     NPCHealth component. The VR player has no NPCHealth, so it can be aimed
///     and shot at for effect but never takes damage.
///   - Optionally use CoverPoint markers when fighting (works fine with none).
///   - Drive Animator parameters (all calls are safe if a parameter is missing).
///
/// EXPECTED ANIMATOR PARAMETERS (names are editable below):
///   bool    IsRunning   - true while moving
///   bool    IsAiming    - true while attacking / peeking from cover
///   trigger Shoot       - fired once per shot
///   trigger Die         - fired once on death
///
/// LAYER SETUP (Project Settings -> Tags and Layers, then assign per object):
///   targetLayers   - layers this NPC treats as hostile. Put the opposing
///                    faction's NPCs here, plus the Player layer if you want the
///                    NPC to aim at the player. (Allies should be on a layer NOT
///                    in this mask so the NPC ignores them.)
///   obstacleLayers - solid geometry that blocks sight/bullets (walls, crates).
///   shootableLayers- what a bullet ray can hit; usually targets + obstacles +
///                    default so shots stop on walls.
///
/// PREFAB SETUP:
///   - Add NavMeshAgent + NPCHealth + this component to the NPC root.
///   - (Optional) Assign eyePoint (head) and firePoint (muzzle). If left empty,
///     sensible fallbacks (~1.6 m for eyes, eyePoint for the muzzle) are used.
///   - Bake a NavMesh (Window -> AI -> Navigation) so movement works.
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(NPCHealth))]
[DisallowMultipleComponent]
public class NPCBattleAI : MonoBehaviour
{
    public enum State { Idle, Chase, TakeCover, Attack, Dead }

    [Header("Detection")]
    [SerializeField] private float detectionRadius = 20f;
    [Range(0f, 360f)]
    [SerializeField] private float fieldOfViewAngle = 120f;
    [Tooltip("Layers this NPC treats as targets (enemy NPCs and/or the player).")]
    [SerializeField] private LayerMask targetLayers;
    [Tooltip("Solid geometry that blocks line of sight (walls, crates).")]
    [SerializeField] private LayerMask obstacleLayers;
    [Tooltip("Eye origin used for sight checks. Falls back to ~1.6 m above the pivot.")]
    [SerializeField] private Transform eyePoint;
    [Tooltip("How often (seconds) the NPC re-scans for the best target.")]
    [SerializeField] private float retargetInterval = 0.25f;

    [Header("Movement")]
    [SerializeField] private float chaseSpeed = 3.5f;
    [SerializeField] private float stoppingDistance = 1.5f;
    [Tooltip("How fast the NPC turns to face its target while attacking (deg/sec).")]
    [SerializeField] private float turnSpeed = 360f;

    [Header("Attack")]
    [Tooltip("Muzzle / fire origin. Falls back to eyePoint, then chest height.")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private float attackRange = 15f;
    [Tooltip("Shots per second.")]
    [SerializeField] private float fireRate = 1.5f;
    [SerializeField] private float damagePerShot = 12f;
    [Tooltip("Random aim spread in degrees (0 = perfect aim).")]
    [SerializeField] private float spreadDegrees = 2.5f;
    [SerializeField] private float shotRange = 30f;
    [Tooltip("Layers a bullet ray can hit. Set to Targets + Obstacles + Default.")]
    [SerializeField] private LayerMask shootableLayers = ~0;

    [Header("Cover")]
    [SerializeField] private bool useCover = true;
    [SerializeField] private float coverSearchRadius = 12f;
    [Tooltip("Chance (0..1) the NPC chooses cover instead of attacking outright.")]
    [Range(0f, 1f)]
    [SerializeField] private float coverPreference = 0.5f;
    [SerializeField] private float minTimeInCover = 2f;
    [SerializeField] private float maxTimeInCover = 4f;

    [Header("Effects (optional)")]
    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip shotSound;
    [Tooltip("Optional brief shot line. Add a LineRenderer and assign it here.")]
    [SerializeField] private LineRenderer tracer;
    [SerializeField] private float tracerDuration = 0.04f;

    [Header("Animator (optional)")]
    [SerializeField] private Animator animator;
    [SerializeField] private string runParam = "IsRunning";
    [SerializeField] private string aimParam = "IsAiming";
    [SerializeField] private string shootParam = "Shoot";
    [SerializeField] private string dieParam = "Die";

    [Header("Debug")]
    [SerializeField] private bool drawGizmos = true;

    private NavMeshAgent agent;
    private NPCHealth health;
    private State state = State.Idle;
    private Transform target;

    private float nextFireTime;
    private float nextRetargetTime;
    private float coverExitTime;
    private CoverPoint currentCover;

    private HashSet<string> animatorParams;
    private bool warnedNoNavMesh;

    private Vector3 EyePosition => eyePoint != null ? eyePoint.position : transform.position + Vector3.up * 1.6f;
    private Vector3 FireOrigin => firePoint != null ? firePoint.position : EyePosition;

    public State CurrentState => state;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<NPCHealth>();
        CacheAnimatorParams();

        if (agent != null)
        {
            agent.speed = chaseSpeed;
            agent.stoppingDistance = stoppingDistance;
        }
    }

    private void OnEnable()
    {
        if (health != null) health.OnDied.AddListener(HandleDeath);
    }

    private void OnDisable()
    {
        if (health != null) health.OnDied.RemoveListener(HandleDeath);
        ReleaseCover();
    }

    private void Update()
    {
        if (state == State.Dead) return;

        if (Time.time >= nextRetargetTime)
        {
            nextRetargetTime = Time.time + retargetInterval;
            target = FindBestTarget();
        }

        switch (state)
        {
            case State.Idle:      TickIdle();      break;
            case State.Chase:     TickChase();     break;
            case State.TakeCover: TickTakeCover(); break;
            case State.Attack:    TickAttack();    break;
        }

        UpdateLocomotionAnimation();
    }

    // ---------------------------------------------------------------- states

    private void TickIdle()
    {
        StopAgent();
        if (target != null) EnterCombat();
    }

    private void EnterCombat()
    {
        if (target == null) { SetState(State.Idle); return; }

        if (useCover && CoverPoint.All.Count > 0 && Random.value < coverPreference && TryGoToCover())
        {
            SetState(State.TakeCover);
            return;
        }

        float dist = Vector3.Distance(transform.position, target.position);
        if (dist <= attackRange && HasLineOfSight(target)) SetState(State.Attack);
        else SetState(State.Chase);
    }

    private void TickChase()
    {
        if (target == null) { SetState(State.Idle); return; }

        if (Vector3.Distance(transform.position, target.position) <= attackRange && HasLineOfSight(target))
        {
            SetState(State.Attack);
            return;
        }

        MoveTo(target.position);
    }

    private void TickAttack()
    {
        if (target == null) { SetState(State.Idle); return; }

        float dist = Vector3.Distance(transform.position, target.position);
        bool los = HasLineOfSight(target);

        if (dist > attackRange || !los)
        {
            // Lost the shot: optionally reposition to cover, otherwise chase.
            if (useCover && CoverPoint.All.Count > 0 && Random.value < coverPreference && TryGoToCover())
                SetState(State.TakeCover);
            else
                SetState(State.Chase);
            return;
        }

        StopAgent();
        FaceTarget();
        SetAiming(true);
        TryFire(10f);
    }

    private void TickTakeCover()
    {
        if (target == null) { ReleaseCover(); SetState(State.Idle); return; }
        if (currentCover == null) { SetState(State.Chase); return; }

        float distToCover = Vector3.Distance(transform.position, currentCover.transform.position);
        if (distToCover > stoppingDistance + 0.5f)
        {
            MoveTo(currentCover.transform.position);
            return;
        }

        // Arrived: hold for a while, peek and fire when there is a clean shot.
        StopAgent();
        FaceTarget();
        SetAiming(true);

        if (HasLineOfSight(target) && Vector3.Distance(transform.position, target.position) <= attackRange)
            TryFire(12f);

        if (Time.time >= coverExitTime)
        {
            ReleaseCover();
            SetState(State.Attack); // re-evaluate (may chase if now out of range)
        }
    }

    // ---------------------------------------------------------------- combat

    private void TryFire(float facingToleranceDeg)
    {
        if (Time.time < nextFireTime) return;
        if (!IsFacingTarget(facingToleranceDeg)) return;

        nextFireTime = Time.time + (fireRate > 0f ? 1f / fireRate : 1f);
        Shoot();
    }

    private void Shoot()
    {
        PlayShootAnim();
        if (muzzleFlash != null) muzzleFlash.Play();
        if (audioSource != null && shotSound != null) audioSource.PlayOneShot(shotSound);

        Vector3 origin = FireOrigin;
        Vector3 aimAt = target != null ? TargetAimPoint(target) : origin + transform.forward * shotRange;
        Vector3 dir = (aimAt - origin).normalized;

        if (spreadDegrees > 0f)
        {
            dir = Quaternion.Euler(
                Random.Range(-spreadDegrees, spreadDegrees),
                Random.Range(-spreadDegrees, spreadDegrees),
                0f) * dir;
        }

        Vector3 endPoint = origin + dir * shotRange;

        if (Physics.Raycast(origin, dir, out RaycastHit hit, shotRange, shootableLayers, QueryTriggerInteraction.Ignore))
        {
            endPoint = hit.point;

            // Damage ONLY objects that have NPCHealth. The player has none, so the
            // player is never damaged. Also never damage ourselves.
            NPCHealth hitHealth = hit.collider.GetComponentInParent<NPCHealth>();
            if (hitHealth != null && hitHealth != health)
                hitHealth.TakeDamage(damagePerShot);
        }

        if (tracer != null) StartCoroutine(ShowTracer(origin, endPoint));
    }

    private IEnumerator ShowTracer(Vector3 a, Vector3 b)
    {
        tracer.positionCount = 2;
        tracer.SetPosition(0, a);
        tracer.SetPosition(1, b);
        tracer.enabled = true;
        yield return new WaitForSeconds(tracerDuration);
        if (tracer != null) tracer.enabled = false;
    }

    // ---------------------------------------------------------------- detection

    private Transform FindBestTarget()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius, targetLayers, QueryTriggerInteraction.Ignore);

        Transform best = null;
        float bestDist = float.MaxValue;

        foreach (Collider col in hits)
        {
            if (col == null) continue;
            if (col.transform == transform || col.transform.IsChildOf(transform)) continue; // ignore self

            Vector3 to = TargetAimPoint(col.transform) - EyePosition;
            float dist = to.magnitude;
            if (dist > detectionRadius) continue;

            // Horizontal field-of-view check.
            Vector3 flat = to; flat.y = 0f;
            if (flat.sqrMagnitude > 0.0001f && Vector3.Angle(transform.forward, flat) > fieldOfViewAngle * 0.5f)
                continue;

            if (!HasLineOfSight(col.transform)) continue;

            if (dist < bestDist) { bestDist = dist; best = col.transform; }
        }

        return best;
    }

    private bool HasLineOfSight(Transform t)
    {
        if (t == null) return false;

        Vector3 origin = EyePosition;
        Vector3 aimAt = TargetAimPoint(t);
        Vector3 dir = aimAt - origin;
        float dist = dir.magnitude;
        if (dist < 0.01f) return true;

        if (Physics.Raycast(origin, dir.normalized, out RaycastHit hit, dist, obstacleLayers, QueryTriggerInteraction.Ignore))
        {
            // An obstacle is blocking unless the thing we hit is the target itself.
            if (hit.transform != t && !hit.transform.IsChildOf(t))
                return false;
        }

        return true;
    }

    private Vector3 TargetAimPoint(Transform t)
    {
        Collider c = t.GetComponentInChildren<Collider>();
        if (c != null) return c.bounds.center;
        return t.position + Vector3.up * 1.2f;
    }

    // ---------------------------------------------------------------- cover

    private bool TryGoToCover()
    {
        if (target == null) return false;

        CoverPoint c = CoverPoint.FindBestCover(transform.position, target.position, coverSearchRadius);
        if (c == null) return false;

        ReleaseCover();
        currentCover = c;
        currentCover.Occupy();
        coverExitTime = Time.time + Random.Range(minTimeInCover, maxTimeInCover);
        MoveTo(currentCover.transform.position);
        return true;
    }

    private void ReleaseCover()
    {
        if (currentCover != null) currentCover.Release();
        currentCover = null;
    }

    // ---------------------------------------------------------------- movement

    private void MoveTo(Vector3 destination)
    {
        if (!EnsureAgentReady()) return;
        agent.isStopped = false;
        agent.speed = chaseSpeed;
        agent.SetDestination(destination);
    }

    private void StopAgent()
    {
        if (agent != null && agent.enabled && agent.isOnNavMesh)
            agent.isStopped = true;
    }

    private bool EnsureAgentReady()
    {
        if (agent == null || !agent.enabled || !agent.isOnNavMesh)
        {
            if (!warnedNoNavMesh)
            {
                Debug.LogWarning(
                    $"{name}: NavMeshAgent missing or not on a baked NavMesh. NPC will fight in place. " +
                    "Bake a NavMesh (Window -> AI -> Navigation) to enable movement.", this);
                warnedNoNavMesh = true;
            }
            return false;
        }
        return true;
    }

    private void FaceTarget()
    {
        if (target == null) return;

        Vector3 dir = target.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f) return;

        Quaternion look = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, look, turnSpeed * Time.deltaTime);
    }

    private bool IsFacingTarget(float toleranceDeg)
    {
        if (target == null) return false;

        Vector3 dir = target.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f) return true;

        return Vector3.Angle(transform.forward, dir) <= toleranceDeg;
    }

    // ---------------------------------------------------------------- state + death

    private void SetState(State next)
    {
        if (state == next) return;
        state = next;

        if (state != State.Attack && state != State.TakeCover)
            SetAiming(false);
    }

    private void HandleDeath()
    {
        state = State.Dead;
        target = null;
        ReleaseCover();

        SetAiming(false);
        SetRunning(false);

        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
            agent.enabled = false;
        }

        PlayDieAnim();

        // NPCHealth handles collider disabling + despawn. Disable this AI so
        // detection / shooting / movement stop immediately.
        enabled = false;
    }

    // ---------------------------------------------------------------- animation

    private void CacheAnimatorParams()
    {
        animatorParams = new HashSet<string>();

        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (animator == null) return;

        foreach (AnimatorControllerParameter p in animator.parameters)
            animatorParams.Add(p.name);
    }

    private bool HasParam(string n) => animator != null && !string.IsNullOrEmpty(n) && animatorParams.Contains(n);

    private void SetRunning(bool v) { if (HasParam(runParam)) animator.SetBool(runParam, v); }
    private void SetAiming(bool v) { if (HasParam(aimParam)) animator.SetBool(aimParam, v); }
    private void PlayShootAnim() { if (HasParam(shootParam)) animator.SetTrigger(shootParam); }
    private void PlayDieAnim() { if (HasParam(dieParam)) animator.SetTrigger(dieParam); }

    private void UpdateLocomotionAnimation()
    {
        if (agent == null) return;
        bool moving = agent.enabled && agent.isOnNavMesh && !agent.isStopped && agent.velocity.sqrMagnitude > 0.05f;
        SetRunning(moving);
    }

    // ---------------------------------------------------------------- gizmos

    private void OnDrawGizmosSelected()
    {
        if (!drawGizmos) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = new Color(1f, 0.5f, 0f);
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Vector3 fwd = transform.forward;
        Quaternion left = Quaternion.Euler(0f, -fieldOfViewAngle * 0.5f, 0f);
        Quaternion right = Quaternion.Euler(0f, fieldOfViewAngle * 0.5f, 0f);
        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(transform.position, left * fwd * detectionRadius);
        Gizmos.DrawRay(transform.position, right * fwd * detectionRadius);
    }
}
