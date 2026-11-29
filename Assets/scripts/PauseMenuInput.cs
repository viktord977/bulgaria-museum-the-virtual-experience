using UnityEngine;
using UnityEngine.XR;

public class PauseMenuInput : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenuCanvas;
    [SerializeField] private XRNode controllerNode = XRNode.LeftHand;

    private bool wasPressed = false;

    private void Update()
    {
        InputDevice device = InputDevices.GetDeviceAtXRNode(controllerNode);

        if (device.TryGetFeatureValue(CommonUsages.menuButton, out bool isPressed))
        {
            if (isPressed && !wasPressed)
            {
                pauseMenuCanvas.SetActive(!pauseMenuCanvas.activeSelf);
            }

            wasPressed = isPressed;
        }
    }
}
