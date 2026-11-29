#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// Editor utility to make objects grabbable in VR and to fix grab colliders that are
/// offset from their mesh (the classic "the grab box isn't on the object" problem).
///
/// This lives in an `Assets/Editor` folder, so it only compiles in the Editor and is
/// never included in a build. It does NOT run automatically — you trigger it from the
/// menu after selecting objects in the Hierarchy.
///
/// HOW TO USE
///   1. Select one or more objects in the scene (the gun, the vase, props, etc.).
///   2. Menu: Tools ▸ VR Museum ▸
///        • "Make Selected Grabbable (no gravity)"  → museum artifacts that should float
///          in place when released (recommended for the vase / fragile exhibits).
///        • "Make Selected Grabbable (with gravity)" → objects that should fall naturally
///          (e.g. the rifle, if you want it to drop).
///        • "Fit Box Collider To Mesh (selected)"   → ONLY re-fits the collider box onto
///          the mesh, without changing anything else. Use this on the gun to fix the
///          misaligned grab box.
///   3. The actions are undoable (Ctrl/Cmd+Z) and mark the scene dirty so you can save.
///
/// WHAT "Make Grabbable" ADDS (only if missing):
///   • a Collider (a BoxCollider auto-fitted to the object's renderers),
///   • a Rigidbody (required by XR Grab Interactable),
///   • an XR Grab Interactable component.
/// If the object already has these, they are kept; a default/unfitted box collider is re-fitted.
/// </summary>
public static class VRGrabbableTools
{
    private const string Menu = "Tools/VR Museum/";

    [MenuItem(Menu + "Make Selected Grabbable (no gravity)", false, 0)]
    private static void MakeGrabbableNoGravity() => MakeGrabbable(false);

    [MenuItem(Menu + "Make Selected Grabbable (with gravity)", false, 1)]
    private static void MakeGrabbableWithGravity() => MakeGrabbable(true);

    [MenuItem(Menu + "Fit Box Collider To Mesh (selected)", false, 20)]
    private static void FitCollidersMenu()
    {
        GameObject[] sel = Selection.gameObjects;
        if (sel.Length == 0)
        {
            Debug.LogWarning("[VRGrabbableTools] Select one or more objects in the Hierarchy first.");
            return;
        }

        int fitted = 0;
        foreach (GameObject go in sel)
        {
            BoxCollider box = go.GetComponent<BoxCollider>();
            if (box == null)
                box = Undo.AddComponent<BoxCollider>(go);
            else
                Undo.RecordObject(box, "Fit Box Collider");

            if (FitBoxCollider(go.transform, box))
            {
                fitted++;
                EditorUtility.SetDirty(go);
            }
            else
            {
                Debug.LogWarning($"[VRGrabbableTools] '{go.name}' has no MeshFilter/SkinnedMeshRenderer to fit a collider to.", go);
            }
        }
        Debug.Log($"[VRGrabbableTools] Fitted box collider(s) on {fitted} object(s).");
    }

    private static void MakeGrabbable(bool useGravity)
    {
        GameObject[] sel = Selection.gameObjects;
        if (sel.Length == 0)
        {
            Debug.LogWarning("[VRGrabbableTools] Select one or more objects in the Hierarchy first.");
            return;
        }

        int count = 0;
        foreach (GameObject go in sel)
        {
            Undo.RegisterFullObjectHierarchyUndo(go, "Make Grabbable");

            // 1) Collider — ensure one exists and is actually on the mesh.
            Collider col = go.GetComponent<Collider>();
            if (col == null)
            {
                BoxCollider box = Undo.AddComponent<BoxCollider>(go);
                FitBoxCollider(go.transform, box);
            }
            else if (col is BoxCollider existingBox && IsDefaultBox(existingBox))
            {
                // A 1x1x1 box at origin is Unity's default; it almost never matches an
                // imported model, so re-fit it to the mesh (fixes the offset grab box).
                FitBoxCollider(go.transform, existingBox);
            }

            // 2) Rigidbody — XR Grab Interactable requires one.
            Rigidbody rb = go.GetComponent<Rigidbody>();
            if (rb == null) rb = Undo.AddComponent<Rigidbody>(go);
            rb.useGravity = useGravity;
            rb.isKinematic = false;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            // 3) The grab interactable.
            XRGrabInteractable grab = go.GetComponent<XRGrabInteractable>();
            if (grab == null) grab = Undo.AddComponent<XRGrabInteractable>(go);
            // Grab the object where the hand actually touches it, instead of snapping its
            // pivot into the hand — feels right for irregular props like a rifle or vase.
            grab.useDynamicAttach = true;

            EditorUtility.SetDirty(go);
            count++;
        }
        Debug.Log($"[VRGrabbableTools] Made {count} object(s) grabbable (gravity = {useGravity}). " +
                  "Press Ctrl/Cmd+Z to undo, then save the scene to keep the changes.");
    }

    // ---------------------------------------------------------------- helpers

    private static bool IsDefaultBox(BoxCollider b)
    {
        return b.center == Vector3.zero
            && Mathf.Approximately(b.size.x, 1f)
            && Mathf.Approximately(b.size.y, 1f)
            && Mathf.Approximately(b.size.z, 1f);
    }

    /// <summary>Fit a BoxCollider tightly around all child meshes, in the collider's local space.</summary>
    private static bool FitBoxCollider(Transform target, BoxCollider box)
    {
        if (!TryComputeLocalBounds(target, out Bounds local)) return false;
        box.center = local.center;
        box.size = local.size;
        return true;
    }

    /// <summary>
    /// Combined bounds of every child mesh, expressed in <paramref name="target"/>'s local
    /// space (so child transforms and rotations are handled correctly).
    /// </summary>
    private static bool TryComputeLocalBounds(Transform target, out Bounds localBounds)
    {
        localBounds = new Bounds();
        bool has = false;
        Matrix4x4 worldToLocal = target.worldToLocalMatrix;

        foreach (MeshFilter mf in target.GetComponentsInChildren<MeshFilter>())
        {
            if (mf.sharedMesh == null) continue;
            AddMeshBounds(mf.sharedMesh.bounds, mf.transform, worldToLocal, ref localBounds, ref has);
        }

        foreach (SkinnedMeshRenderer smr in target.GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            if (smr.sharedMesh == null) continue;
            AddMeshBounds(smr.sharedMesh.bounds, smr.transform, worldToLocal, ref localBounds, ref has);
        }

        return has;
    }

    private static void AddMeshBounds(Bounds meshBounds, Transform meshTransform, Matrix4x4 worldToLocal, ref Bounds acc, ref bool has)
    {
        Vector3 c = meshBounds.center;
        Vector3 e = meshBounds.extents;

        for (int i = 0; i < 8; i++)
        {
            Vector3 corner = c + new Vector3(
                (i & 1) == 0 ? -e.x : e.x,
                (i & 2) == 0 ? -e.y : e.y,
                (i & 4) == 0 ? -e.z : e.z);

            Vector3 world = meshTransform.TransformPoint(corner);
            Vector3 localPoint = worldToLocal.MultiplyPoint3x4(world);

            if (!has) { acc = new Bounds(localPoint, Vector3.zero); has = true; }
            else acc.Encapsulate(localPoint);
        }
    }
}
#endif
