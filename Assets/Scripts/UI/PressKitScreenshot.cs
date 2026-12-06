using UnityEngine;
using UnityEngine.InputSystem;
using System.IO;

public class PressKitScreenshot : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.f12Key.wasPressedThisFrame)
        {
            string path = Path.Combine(
                System.Environment.GetFolderPath(
                    System.Environment.SpecialFolder.Desktop),
                "Infernum_" +
                System.DateTime.Now.ToString("yyyyMMdd_HHmmss") +
                ".png"
            );

            ScreenCapture.CaptureScreenshot(path);
            Debug.Log("Screenshot saved: " + path);
        }
    }
}
