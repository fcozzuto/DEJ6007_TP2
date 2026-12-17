using System.IO;
using UnityEditor;
using UnityEngine;

public static class ExportWeaponIcon
{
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

    [MenuItem("Assets/Save Render Texture as PNG", true)]
    private static bool CanSave()
    {
        return EditorApplication.isPlaying
            && Selection.activeObject is RenderTexture;
    }
}