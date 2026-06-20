using UnityEditor;
using UnityEngine;

public class CreateCircleOutlineSprite
{
    [MenuItem("Assets/Create/Circle Outline Sprite")]
    public static void CreateSprite()
    {
        int size = 256;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[size * size];
        
        // Fill with transparent
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = new Color(1, 1, 1, 0);

        float radius = size * 0.4f;
        float thickness = 12f;
        float center = size * 0.5f;

        // Draw circle outline
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center;
                float dy = y - center;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);

                if (dist >= radius - thickness * 0.5f && dist <= radius + thickness * 0.5f)
                {
                    pixels[y * size + x] = new Color(1, 1, 1, 1);
                }
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();

        // Save texture
        string path = "Assets/Sprites/circle_outline.png";
        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
        System.IO.File.WriteAllBytes(path, texture.EncodeToPNG());
        
        AssetDatabase.ImportAsset(path);
        
        // Configure as sprite
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.filterMode = FilterMode.Bilinear;
        importer.SaveAndReimport();

        Debug.Log("Circle outline sprite created at " + path);
        Object.DestroyImmediate(texture);
    }
}
