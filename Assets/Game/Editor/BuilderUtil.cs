using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace UniQuest.EditorTools
{
    // Petits outils partagés par le générateur
    public static class BuilderUtil
    {
        public const string Root = "Assets/Game";
        public const string Art = Root + "/Art";
        public const string DataDir = Root + "/Data";
        public const string PrefabDir = Root + "/Prefabs";
        public const string SceneDir = Root + "/Scenes";
        public const string ResourcesDir = Root + "/Resources/UniQuest";

        // Crée un dossier s'il n'existe pas
        public static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        // Remplit un champ, même privé
        public static void Set(UnityEngine.Object target, string field, object value)
        {
            var so = new SerializedObject(target);
            var p = so.FindProperty(field);
            if (p == null)
            {
                Debug.LogError($"[UniQuest] Champ '{field}' introuvable sur {target.GetType().Name}");
                return;
            }

            if (value == null) p.objectReferenceValue = null;
            else if (value is UnityEngine.Object) p.objectReferenceValue = (UnityEngine.Object)value;
            else if (value is Array)
            {
                var arr = (Array)value;
                p.arraySize = arr.Length;
                for (int i = 0; i < arr.Length; i++)
                    p.GetArrayElementAtIndex(i).objectReferenceValue = arr.GetValue(i) as UnityEngine.Object;
            }
            else if (value is Enum) p.intValue = Convert.ToInt32(value);
            else if (value is int) p.intValue = (int)value;
            else if (value is float) p.floatValue = (float)value;
            else if (value is bool) p.boolValue = (bool)value;
            else if (value is string) p.stringValue = (string)value;
            else if (value is Color) p.colorValue = (Color)value;
            else if (value is Vector2) p.vector2Value = (Vector2)value;
            else if (value is Vector2Int) p.vector2IntValue = (Vector2Int)value;
            else Debug.LogError($"[UniQuest] Type non géré pour '{field}' : {value.GetType().Name}");

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        public static Sprite LoadSprite(string path)
        {
            var s = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (s == null) Debug.LogWarning($"[UniQuest] Sprite introuvable : {path}");
            return s;
        }

        // Import d'un sprite pixel art
        public static void ConfigureSprite(string path, float pixelsPerUnit, Vector4 border = default(Vector4), Vector2? pivot = null)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return;

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.spritePixelsPerUnit = pixelsPerUnit;

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteBorder = border;
            if (pivot.HasValue)
            {
                settings.spriteAlignment = (int)SpriteAlignment.Custom;
                settings.spritePivot = pivot.Value;
            }
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
        }

        // Configure tous les PNG d'un dossier
        public static void ConfigureFolder(string folder, float ppu, Vector2? pivot = null)
        {
            if (!AssetDatabase.IsValidFolder(folder)) return;
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { folder }))
                ConfigureSprite(AssetDatabase.GUIDToAssetPath(guid), ppu, default(Vector4), pivot);
        }

        // Crée l'asset s'il n'existe pas encore
        public static T CreateOrLoad<T>(T fresh, string path) where T : UnityEngine.Object
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;
            AssetDatabase.CreateAsset(fresh, path);
            return fresh;
        }

        // Ajoute un tag au projet s'il n'existe pas
        public static void EnsureTag(string tag)
        {
            var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
            if (assets == null || assets.Length == 0) { Debug.LogError("[UniQuest] TagManager introuvable."); return; }
            var so = new SerializedObject(assets[0]);
            var tags = so.FindProperty("tags");
            for (int i = 0; i < tags.arraySize; i++)
                if (tags.GetArrayElementAtIndex(i).stringValue == tag) return;
            tags.InsertArrayElementAtIndex(tags.arraySize);
            tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
            so.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
        }
    }
}
