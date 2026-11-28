using System;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NocturneBlade
{
    // Press F12 while playing in Unity Editor to instantly save clean 16:9 PNG screenshots to StoreSubmission/LiveScreenshots/!
    public class StoreScreenshotHelper : MonoBehaviour
    {
        private void Update()
        {
#if UNITY_EDITOR
            var kb = Keyboard.current;
            if (kb != null && kb.f12Key.wasPressedThisFrame)
            {
                string dir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "StoreSubmission", "LiveScreenshots");
                Directory.CreateDirectory(dir);
                string file = Path.Combine(dir, $"LiveShot_{DateTime.Now:HHmmss_fff}.png");
                ScreenCapture.CaptureScreenshot(file, 1);
                Debug.Log($"[NOCTURNE BLADE] Store screenshot saved: {file}");
            }
#endif
        }
    }
}
