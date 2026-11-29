using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Health, damage and death/despawn for a single NPC soldier.
///
/// Design note for this museum project: only NPCs carry an NPCHealth component.
/// The VR player intentionally has NO NPCHealth, so bullets can be fired AT the
/// player for visual effect but can never reduce the player's (unlimited) health.
///
/// SETUP (on the NPC root GameObject):
///   1. Add this component.
///   2. Set Max Health.
///   3. (Optional) Drag in an NPCHealthBar (a small world-space Canvas child).
///   4. NPCBattleAI listens to OnDied automatically to stop combat + play the
///      death animation. Despawn + collider disabling are handled here.
/// </summary>
[DisallowMultipleComponent]
public class NPCHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;

    [Header("Health Bar (optional)")]
    [SerializeField] private NPCHealthBar healthBar;
    [Tooltip("Hide the bar while the NPC is at full health.")]
    [SerializeField] private bool hideHealthBarWhenFull = false;

    [Header("Death")]
    [Tooltip("Seconds after death before the GameObject is destroyed. Use a negative value to never despawn.")]
    [SerializeField] private float despawnDelay = 4f;
    [SerializeField] private bool disableCollidersOnDeath = true;
    [Tooltip("Small delay before colliders are disabled so the body does not sink through the floor mid-animation.")]
    [SerializeField] private float disableCollidersAfter = 0.5f;

    [Header("Events")]
    public UnityEvent OnDamaged = new UnityEvent();
    public UnityEvent OnDied = new UnityEvent();

    public float MaxHealth => maxHealth;
    public float CurrentHealth { get; private set; }
    public bool IsDead { get; private set; }

    private void Awake()
    {
        CurrentHealth = maxHealth;
        IsDead = false;
        UpdateHealthBar();
    }

    /// <summary>Apply damage. Ignored when already dead or amount &lt;= 0.</summary>
    public void TakeDamage(float amount)
    {
        if (IsDead || amount <= 0f) return;

        CurrentHealth = Mathf.Clamp(CurrentHealth - amount, 0f, maxHealth);
        UpdateHealthBar();
        OnDamaged.Invoke();

        if (CurrentHealth <= 0f)
            Die();
    }

    /// <summary>Optional healing (handy for testing or future medic NPCs).</summary>
    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f) return;

        CurrentHealth = Mathf.Clamp(CurrentHealth + amount, 0f, maxHealth);
        UpdateHealthBar();
    }

    /// <summary>Force death immediately (also called automatically when health hits 0).</summary>
    public void Die()
    {
        if (IsDead) return;
        IsDead = true;

        if (healthBar != null)
            healthBar.Hide();

        // Let combat / animation systems (NPCBattleAI) react first.
        OnDied.Invoke();

        if (disableCollidersOnDeath)
            StartCoroutine(DisableCollidersRoutine());

        if (despawnDelay >= 0f)
            StartCoroutine(DespawnRoutine());
    }

    private IEnumerator DisableCollidersRoutine()
    {
        yield return new WaitForSeconds(Mathf.Max(0f, disableCollidersAfter));

        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach (Collider col in colliders)
            if (col != null) col.enabled = false;
    }

    private IEnumerator DespawnRoutine()
    {
        yield return new WaitForSeconds(despawnDelay);
        Destroy(gameObject);
    }

    private void UpdateHealthBar()
    {
        if (healthBar == null) return;

        float t = maxHealth > 0f ? CurrentHealth / maxHealth : 0f;
        healthBar.SetHealth01(t);

        if (hideHealthBarWhenFull)
        {
            if (t >= 0.999f) healthBar.Hide();
            else healthBar.Show();
        }
    }
}
