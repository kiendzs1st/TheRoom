using System.IO;
using UnityEngine;
using System;

public class CaptureManager : MonoBehaviour {

    [Serializable]
    public enum Resolution {
        FullHD_1920_1080,
        Icon_512_512,
    }

    private const string IMAGE_EXTENSION = ".png";

    [SerializeField] private Resolution resolution;
    [SerializeField] private string screenShotName = "screenshot";
    [SerializeField] private string targetPath = "";
    [SerializeField] private Color backgroundColor;

    private void GetWidthHeight(ref int width, ref int height) {

        (width, height) = resolution switch {
            Resolution.FullHD_1920_1080 => (1920, 1080),
            Resolution.Icon_512_512 => (512, 512),
            _ => (0, 0),
        };

    }
    private bool IsPathValid(string path) {
        char[] invalidChars = Path.GetInvalidPathChars();
        return !string.IsNullOrWhiteSpace(path) && path.IndexOfAny(invalidChars) < 0;
    }

    [ContextMenu("Take Screenshot")]
    public void TakeScreenshot() {

        int width = 0;
        int height = 0;
        GetWidthHeight(ref width, ref height);

        Camera.main.clearFlags = CameraClearFlags.SolidColor;
        Camera.main.backgroundColor = backgroundColor;

        RenderTexture rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
        Camera.main.targetTexture = rt;

        Texture2D screenshot = new Texture2D(width, height, TextureFormat.ARGB32, false);
        Camera.main.Render();
        RenderTexture.active = rt;
        screenshot.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        screenshot.Apply();

        Camera.main.targetTexture = null;
        RenderTexture.active = null;
        Destroy(rt);

        byte[] bytes = screenshot.EncodeToPNG();
        string dataPath = targetPath == "" ? Application.persistentDataPath : targetPath;
        if (!IsPathValid(dataPath))
            Debug.LogError("Path is invalid!");
        string fullPath = Path.Combine(dataPath, $"{screenShotName}{IMAGE_EXTENSION}");
        File.WriteAllBytes(fullPath, bytes);
        Debug.Log("Saved screenshot to: " + fullPath);
    }
}
