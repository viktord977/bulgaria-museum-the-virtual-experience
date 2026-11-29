using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;
using UnityEngine.XR.OpenXR.Features.Interactions;
using Object = UnityEngine.Object;

// Runs the real Hub / SecondScene and drives them the way a Quest controller would.
// Gameplay classes live in Assembly-CSharp (no asmdef), so they are reached by name + reflection.
public class PauseAndVaseTests
{
    private readonly List<string> exceptions = new List<string>();

    [SetUp]
    public void SetUp()
    {
        exceptions.Clear();
        LogAssert.ignoreFailingMessages = true;
        Application.logMessageReceived += OnLog;
    }

    [TearDown]
    public void TearDown()
    {
        Application.logMessageReceived -= OnLog;

        // Remove persistent managers so tests don't leak into each other.
        foreach (string typeName in new[] { "PauseSystem", "MusicManager", "GameSettings", "AudioSettingsManager", "LanguageManager" })
        {
            Type type = GameType(typeName);
            if (type == null) continue;
            foreach (Object o in Object.FindObjectsByType(type, FindObjectsInactive.Include, FindObjectsSortMode.None))
                Object.Destroy(((Component)o).gameObject);
        }
    }

    private void OnLog(string condition, string stackTrace, LogType type)
    {
        if (type == LogType.Exception)
            exceptions.Add(condition + "\n" + stackTrace);
    }

    // ---------------------------------------------------------------- Pause

    [UnityTest]
    public IEnumerator Pause_LeftMenuButton_OpensAndClosesPauseMenu()
    {
        yield return LoadScene("Hub");

        Type pauseType = GameType("PauseSystem");
        Component pause = (Component)Object.FindFirstObjectByType(pauseType);
        Assert.IsNotNull(pause, "No ACTIVE PauseSystem in Hub (is the GameObject switched off?).");

        GameObject canvas = (GameObject)GetField(pause, "pauseMenuCanvas");
        Assert.IsNotNull(canvas, "PauseSystem.pauseMenuCanvas is not assigned.");
        Assert.IsFalse(canvas.activeSelf, "Pause menu should start hidden.");

        ContinuousMoveProvider move = Object.FindFirstObjectByType<ContinuousMoveProvider>();
        bool moveWasEnabled = move != null && move.enabled;

        var oldBackground = InputSystem.settings.backgroundBehavior;
        var oldEditorBehavior = InputSystem.settings.editorInputBehaviorInPlayMode;
        InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;

        InputSystem.RegisterLayout<OculusTouchControllerProfile.OculusTouchController>();
        var controller = InputSystem.AddDevice<OculusTouchControllerProfile.OculusTouchController>();
        InputSystem.SetDeviceUsage(controller, UnityEngine.InputSystem.CommonUsages.LeftHand);

        try
        {
            yield return null;

            // Press + release the left Quest Touch menu button (bound to XRI Left/Pause).
            yield return PressButton(controller.menu);
            Assert.IsTrue(canvas.activeSelf, "Menu button press did not open the pause menu.");
            if (moveWasEnabled)
                Assert.IsFalse(move.enabled, "Continuous move should be disabled while paused.");

            yield return PressButton(controller.menu);
            Assert.IsFalse(canvas.activeSelf, "Second menu press did not close the pause menu.");
            if (moveWasEnabled)
                Assert.IsTrue(move.enabled, "Continuous move should be re-enabled after resume.");

            // Resume button path (UnityEvent -> ClosePauseMenu).
            yield return PressButton(controller.menu);
            Assert.IsTrue(canvas.activeSelf);
            pauseType.GetMethod("ClosePauseMenu").Invoke(pause, null);
            Assert.IsFalse(canvas.activeSelf, "ClosePauseMenu did not hide the menu.");
        }
        finally
        {
            InputSystem.RemoveDevice(controller);
            InputSystem.settings.backgroundBehavior = oldBackground;
            InputSystem.settings.editorInputBehaviorInPlayMode = oldEditorBehavior;
        }

        Assert.IsEmpty(exceptions, string.Join("\n", exceptions));
    }

    // ---------------------------------------------------------------- Vase

    [UnityTest]
    public IEnumerator Vase_LiftHoverGrabReleaseReturn_Repeatable()
    {
        yield return LoadScene("SecondScene");

        Type vaseType = GameType("MuseumArtifactReturnOnly");
        Component vase = (Component)Object.FindFirstObjectByType(vaseType);
        Assert.IsNotNull(vase, "No MuseumArtifactReturnOnly in SecondScene.");

        XRGrabInteractable grab = vase.GetComponent<XRGrabInteractable>();
        Rigidbody rb = vase.GetComponent<Rigidbody>();
        BoxCollider box = vase.GetComponent<BoxCollider>();
        Transform stand = (Transform)GetField(vase, "returnPoint");
        Quaternion restRotation = vase.transform.rotation;

        Assert.IsNotNull(grab); Assert.IsNotNull(rb); Assert.IsNotNull(box); Assert.IsNotNull(stand);
        Assert.AreEqual("Resting", State(vase));
        Assert.IsFalse(grab.enabled, "Vase must not be grabbable on the stand.");
        Assert.IsTrue(rb.isKinematic, "Vase must be kinematic."); Assert.IsFalse(rb.useGravity, "Vase must not use gravity.");

        // Grab volume must surround the visible mesh.
        Bounds meshBounds = RendererBounds(vase.gameObject);
        Assert.IsTrue(box.bounds.Contains(meshBounds.center), "BoxCollider does not contain the mesh centre.");
        Assert.Less(Vector3.Distance(box.bounds.size, meshBounds.size), meshBounds.size.magnitude * 0.35f,
            $"BoxCollider size {box.bounds.size} does not match mesh size {meshBounds.size}.");

        // Glass-case detector must point at this vase.
        Component detector = (Component)Object.FindFirstObjectByType(GameType("GlassBoxOpenCloseDetector"));
        Assert.IsNotNull(detector);
        Assert.AreSame(vase, GetField(detector, "artifact"), "Glass case 'Artifact' is not this vase.");

        GameObject player = GameObject.FindWithTag("Player");
        Assert.IsNotNull(player, "No Player-tagged XR rig.");
        Collider playerCollider = player.GetComponent<Collider>();
        Assert.IsNotNull(playerCollider, "Player rig has no collider (CharacterController).");

        // Player walks into the exhibit zone -> glass opens -> lift becomes allowed.
        detector.gameObject.SendMessage("OnTriggerEnter", playerCollider);
        float openTime = (float)GetField(detector, "animationDuration");
        yield return new WaitForSeconds(openTime + 0.3f);

        for (int cycle = 1; cycle <= 2; cycle++)
        {
            Button liftButton = (Button)GetField(vase, "liftButton");
            Assert.IsNotNull(liftButton, "No Lift button exists.");
            Assert.IsTrue(liftButton.gameObject.activeInHierarchy, $"Cycle {cycle}: Lift button should be visible while the vase rests in an open case.");
            Assert.IsNotNull(liftButton.GetComponentInParent<Canvas>().GetComponent<UnityEngine.XR.Interaction.Toolkit.UI.TrackedDeviceGraphicRaycaster>(),
                "Lift button canvas cannot receive XR ray input.");

            liftButton.onClick.Invoke();
            Assert.AreEqual("Raising", State(vase));
            Assert.IsFalse(grab.enabled, "Vase must not be grabbable while rising.");

            yield return WaitForState(vase, "Hovering", 3f);
            Vector3 raised = stand.position + Vector3.up * 0.12f;
            Assert.Less(Vector3.Distance(vase.transform.position, raised), 0.01f, $"Cycle {cycle}: vase not 12 cm above the stand.");
            Assert.IsTrue(grab.enabled, "Vase should be grabbable while hovering.");

            // Hovers motionless (no gravity, no drift).
            yield return new WaitForSeconds(1.5f);
            Assert.Less(Vector3.Distance(vase.transform.position, raised), 0.001f, "Vase drifted/fell while hovering.");
            Assert.Less(Quaternion.Angle(vase.transform.rotation, restRotation), 0.5f, "Vase tilted while hovering.");

            // Real XRI grab with a direct interactor (same path as a controller grip).
            XRDirectInteractor hand = CreateHand(grab, box.bounds.center);
            yield return WaitUntil(() => grab.isSelected, 2f, "Direct interactor could not grab the vase.");
            Assert.AreEqual("Held", State(vase));

            Vector3 before = vase.transform.position;
            hand.transform.position += new Vector3(0.3f, 0.1f, 0f);
            yield return null; yield return null;
            Assert.Greater(Vector3.Distance(vase.transform.position, before), 0.2f, "Held vase does not follow the hand.");

            // Release -> glides back to the stand upright and locks.
            hand.selectInput.manualPerformed = false;
            hand.selectInput.manualValue = 0f;
            yield return WaitForState(vase, "Resting", 5f);
            Assert.Less(Vector3.Distance(vase.transform.position, stand.position), 0.01f, "Vase did not return to the stand.");
            Assert.Less(Quaternion.Angle(vase.transform.rotation, restRotation), 1f, "Vase returned tilted.");
            Assert.IsFalse(grab.enabled, "Vase must lock after returning.");
            Assert.IsTrue(rb.isKinematic && !rb.useGravity);

            Object.Destroy(hand.gameObject);
            yield return null;
        }

        // Leaving the zone while holding it: released and returned.
        ((Button)GetField(vase, "liftButton")).onClick.Invoke();
        yield return WaitForState(vase, "Hovering", 3f);
        XRDirectInteractor hand2 = CreateHand(grab, box.bounds.center);
        yield return WaitUntil(() => grab.isSelected, 2f, "Second grab failed.");
        detector.gameObject.SendMessage("OnTriggerExit", playerCollider);
        yield return WaitForState(vase, "Resting", 5f);
        Assert.IsFalse(grab.isSelected, "Vase still held after leaving the zone.");
        Assert.Less(Vector3.Distance(vase.transform.position, stand.position), 0.01f);
        Object.Destroy(hand2.gameObject);

        Assert.IsEmpty(exceptions, string.Join("\n", exceptions));
    }

    // ---------------------------------------------------------------- helpers

    private static Type GameType(string name) => Type.GetType(name + ", Assembly-CSharp");

    private static object GetField(object target, string field)
    {
        FieldInfo info = target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        Assert.IsNotNull(info, $"Field {field} not found on {target.GetType().Name}.");
        return info.GetValue(target);
    }

    private static string State(Component vase) => GetField(vase, "state").ToString();

    private static IEnumerator LoadScene(string sceneName)
    {
        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        Assert.IsNotNull(op, $"Scene {sceneName} is not in the build list.");
        while (!op.isDone) yield return null;
        yield return null;
        yield return null;
    }

    private static IEnumerator PressButton(ButtonControl button)
    {
        SetButton(button, 1f);
        yield return null;
        SetButton(button, 0f);
        yield return null;
    }

    private static void SetButton(ButtonControl button, float value)
    {
        using (StateEvent.From(button.device, out InputEventPtr eventPtr))
        {
            button.WriteValueIntoEvent(value, eventPtr);
            InputSystem.QueueEvent(eventPtr);
        }
        InputSystem.Update();
    }

    private static IEnumerator WaitForState(Component vase, string expected, float timeout)
    {
        float end = Time.time + timeout;
        while (State(vase) != expected && Time.time < end) yield return null;
        Assert.AreEqual(expected, State(vase), $"Vase did not reach {expected} within {timeout}s.");
    }

    private static IEnumerator WaitUntil(Func<bool> condition, float timeout, string message)
    {
        float end = Time.time + timeout;
        while (!condition() && Time.time < end) yield return null;
        Assert.IsTrue(condition(), message);
    }

    private static XRDirectInteractor CreateHand(XRGrabInteractable grab, Vector3 position)
    {
        GameObject go = new GameObject("TestHand");
        go.SetActive(false);
        go.transform.position = position;
        SphereCollider sphere = go.AddComponent<SphereCollider>();
        sphere.isTrigger = true;
        sphere.radius = 0.1f;
        XRDirectInteractor hand = go.AddComponent<XRDirectInteractor>();
        hand.interactionManager = grab.interactionManager;
        hand.selectInput.inputSourceMode = XRInputButtonReader.InputSourceMode.ManualValue;
        hand.selectInput.manualPerformed = true;
        hand.selectInput.manualValue = 1f;
        go.SetActive(true);
        return hand;
    }

    private static Bounds RendererBounds(GameObject root)
    {
        Renderer[] renderers = root.GetComponentsInChildren<Renderer>();
        Assert.IsNotEmpty(renderers, "Vase has no renderer.");
        Bounds b = renderers[0].bounds;
        foreach (Renderer r in renderers) b.Encapsulate(r.bounds);
        return b;
    }
}
