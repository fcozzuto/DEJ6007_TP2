using System.IO;
using UnityEditor;
using UnityEngine;

public static class ExportWeaponIcon
{
    // Exports the selected RenderTexture to a PNG and restores the previous active render target.
    [MenuItem("Assets/Save Render Texture as PNG")]
    private static void Save()
    {
        RenderTexture source =
            Selection.activeObject as RenderTexture;

        string path = EditorUtility.SaveFilePanelInProject(
            "Save weapon icon",
            "Laser",
            "png",
            "Choose where to save the weapon icon."
        );

        if (string.IsNullOrEmpty(path))
            return;

        RenderTexture previous = RenderTexture.active;

        Texture2D image = new Texture2D(
            source.width,
            source.height,
            TextureFormat.RGBA32,
            false
        );

        // ReadPixels uses a global render target, so restore it even if exporting fails.
        try
        {
            RenderTexture.active = source;

            image.ReadPixels(
                new Rect(0, 0, source.width, source.height),
                0,
                0
            );

            image.Apply();
            File.WriteAllBytes(path, image.EncodeToPNG());
        }
        finally
        {
            RenderTexture.active = previous;
            Object.DestroyImmediate(image);
        }

        AssetDatabase.Refresh();
        Debug.Log("Weapon icon saved: " + path);
    }

    // Enables icon export only during Play mode when a RenderTexture is selected.
    [MenuItem("Assets/Save Render Texture as PNG", true)]
    private static bool CanSave()
    {
        return EditorApplication.isPlaying
            && Selection.activeObject is RenderTexture;
    }
}