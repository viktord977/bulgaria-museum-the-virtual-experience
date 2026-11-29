using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Optional marker placed in the scene to define a cover position for NPCs.
///
/// It keeps a static registry of all active cover points, so NPCBattleAI can
/// find cover with ZERO scene wiring. If you never place any CoverPoint, the
/// battle system simply skips cover behaviour and keeps working.
///
/// SETUP:
///   1. Create an empty GameObject where a soldier could crouch (behind a crate,
///      wall corner, sandbags, etc.).
///   2. Add this component. Rotate its blue forward arrow to point toward the
///      open / firing direction (away from the wall) for the nicest results.
///   3. Repeat for as many cover spots as you like. No layers or tags required.
/// </summary>
[DisallowMultipleComponent]
public class CoverPoint : MonoBehaviour
{
    /// <summary>All currently-active cover points in the loaded scenes.</summary>
    public static readonly List<CoverPoint> All = new List<CoverPoint>();

    public bool IsOccupied { get; private set; }

    private void OnEnable()
    {
        if (!All.Contains(this)) All.Add(this);
    }

    private void OnDisable()
    {
        All.Remove(this);
        IsOccupied = false;
    }

    public void Occupy() { IsOccupied = true; }
    public void Release() { IsOccupied = false; }

    /// <summary>
    /// Pick the best cover for an NPC: the nearest free cover within
    /// <paramref name="maxDistance"/> that tends to sit between the NPC and the
    /// threat (so it actually hides the NPC). Returns null when nothing suitable
    /// exists, which callers must handle gracefully.
    /// </summary>
    public static CoverPoint FindBestCover(Vector3 npcPosition, Vector3 threatPosition, float maxDistance, bool requireFree = true)
    {
        CoverPoint best = null;
        float bestScore = float.MaxValue;

        for (int i = 0; i < All.Count; i++)
        {
            CoverPoint c = All[i];
            if (c == null) continue;
            if (requireFree && c.IsOccupied) continue;

            float dist = Vector3.Distance(npcPosition, c.transform.position);
            if (dist > maxDistance) continue;

            // facing ~ -1 when the NPC and the threat are on OPPOSITE sides of the
            // cover (ideal), ~ +1 when they are on the same side (useless cover).
            Vector3 coverToThreat = (threatPosition - c.transform.position).normalized;
            Vector3 coverToNpc = (npcPosition - c.transform.position).normalized;
            float facing = Vector3.Dot(coverToThreat, coverToNpc);

            // Lower score is better: closeness + penalty for poorly-placed cover.
            float score = dist + (facing + 1f) * 2f;
            if (score < bestScore)
            {
                bestScore = score;
                best = c;
            }
        }

        return best;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = IsOccupied ? Color.red : new Color(0.2f, 0.8f, 1f);
        Gizmos.DrawWireSphere(transform.position, 0.4f);
        Gizmos.DrawLine(transform.position, transform.position + transform.forward * 0.8f);
    }
}
