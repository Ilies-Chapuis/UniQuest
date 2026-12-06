using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;
using UniQuest.Data;
using static UniQuest.EditorTools.BuilderUtil;

namespace UniQuest.EditorTools
{
    // Le tileset au format Unity
    public static class TileBuilder
    {
        public const string TilesDir = Root + "/Tiles";
        private const string PaletteName = "UniQuest - Pixel Quest";

        // Crée les assets Tile
        public static void CreateTiles(TilePalette palette)
        {
            EnsureFolder(TilesDir);
            var all = new List<Tile>();
            var sources = new List<KeyValuePair<string, Sprite>>();

            foreach (var path in FindSprites(Art + "/PixelQuest")) sources.Add(new KeyValuePair<string, Sprite>(path, LoadSprite(path)));
            foreach (var s in UsedSprites(palette))
            {
                var path = AssetDatabase.GetAssetPath(s);
                if (sources.All(kv => kv.Value != s)) sources.Add(new KeyValuePair<string, Sprite>(path, s));
            }

            foreach (var kv in sources)
            {
                if (kv.Value == null) continue;
                var tile = TileFor(kv.Key, kv.Value);
                if (tile != null) all.Add(tile);
            }

            palette.tiles = all.ToArray();
            palette.collisionTile = CollisionTile();
            EditorUtility.SetDirty(palette);
            AssetDatabase.SaveAssets();

            var inPalette = new List<Tile>(all);
            if (palette.collisionTile != null) inPalette.Add(palette.collisionTile);
            BuildTilePalette(inPalette);
        }

        // Asset Tile d'un sprite
        private static Tile TileFor(string spritePath, Sprite sprite)
        {
            string rel;
            if (spritePath.StartsWith(Art + "/"))
            {
                rel = spritePath.Substring(Art.Length + 1);
            }
            else
            {
                rel = Path.GetFileName(spritePath);
            }
            rel = rel.Replace("PixelQuest/Tiles/", "PixelQuest/");
            if (rel.StartsWith("Tiles/")) rel = "Provisoires/" + rel.Substring("Tiles/".Length);
            string dir = TilesDir + "/" + Path.GetDirectoryName(rel).Replace('\\', '/');
            EnsureFolderRecursive(dir);
            string assetPath = dir + "/" + Path.GetFileNameWithoutExtension(rel) + ".asset";

            var tile = AssetDatabase.LoadAssetAtPath<Tile>(assetPath);
            if (tile == null)
            {
                tile = ScriptableObject.CreateInstance<Tile>();
                AssetDatabase.CreateAsset(tile, assetPath);
            }
            tile.sprite = sprite;
            tile.colliderType = Tile.ColliderType.None;
            EditorUtility.SetDirty(tile);
            return tile;
        }

        // Tuile de collision, créée même sans son image
        private static Tile CollisionTile()
        {
            string dir = TilesDir + "/PixelQuest";
            EnsureFolderRecursive(dir);
            string path = dir + "/Collision.asset";
            var tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
            if (tile == null)
            {
                tile = ScriptableObject.CreateInstance<Tile>();
                AssetDatabase.CreateAsset(tile, path);
            }
            var sprite = LoadSprite(Art + "/PixelQuest/Collision.png");
            if (sprite != null) tile.sprite = sprite;
            tile.colliderType = Tile.ColliderType.Grid;
            EditorUtility.SetDirty(tile);
            AssetDatabase.SaveAssets();
            return AssetDatabase.LoadAssetAtPath<Tile>(path) ?? tile;
        }

        private static IEnumerable<string> FindSprites(string folder)
        {
            if (!AssetDatabase.IsValidFolder(folder)) yield break;
            foreach (var guid in AssetDatabase.FindAssets("t:Sprite", new[] { folder }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.EndsWith(".png")) yield return path;
            }
        }

        private static IEnumerable<Sprite> UsedSprites(TilePalette palette)
        {
            foreach (var r in palette.rules)
            {
                if (r == null) continue;
                if (r.sprite != null) yield return r.sprite;
                if (r.variants != null) foreach (var v in r.variants) if (v != null) yield return v;
                if (r.edges != null) foreach (var e in r.edges) if (e != null) yield return e;
            }
        }

        private static void EnsureFolderRecursive(string path)
        {
            var parts = path.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }

        // Refait la Tile Palette
        private static void BuildTilePalette(List<Tile> tiles)
        {
            string folder = TilesDir + "/Palettes";
            EnsureFolderRecursive(folder);
            string prefabPath = folder + "/" + PaletteName + ".prefab";
            if (File.Exists(prefabPath)) AssetDatabase.DeleteAsset(prefabPath);

            GameObject created = null;
            try { created = CreatePaletteAsset(folder, PaletteName); }
            catch (Exception e) { Debug.Log("[UniQuest] GridPaletteUtility indisponible (" + e.Message + "), palette faite à la main."); }
            if (created == null) created = ManualPalette(prefabPath);
            if (created == null) return;

            prefabPath = AssetDatabase.GetAssetPath(created);
            var root = PrefabUtility.LoadPrefabContents(prefabPath);
            try
            {
                var map = root.GetComponentInChildren<Tilemap>();
                var families = tiles.GroupBy(t => Family(AssetDatabase.GetAssetPath(t))).OrderBy(g => g.Key);
                int y = 0;
                foreach (var family in families)
                {
                    int x = 0;
                    foreach (var tile in family.OrderBy(t => t.name))
                    {
                        if (x == 12) { x = 0; y--; }
                        map.SetTile(new Vector3Int(x++, y, 0), tile);
                    }
                    y -= 2;
                }
                PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        // Famille = dossier
        private static string Family(string assetPath)
        {
            return Path.GetDirectoryName(assetPath).Replace('\\', '/');
        }

        // Palette faite à la main : prefab Grid + Tilemap + réglages GridPalette
        private static GameObject ManualPalette(string prefabPath)
        {
            var settingsType = FindType("UnityEditor.GridPalette") ?? FindType("UnityEditor.Tilemaps.GridPalette");
            if (settingsType == null)
            {
                Debug.LogWarning("[UniQuest] Tile Palette non créée : installe le paquet « 2D Tilemap Editor » " +
                                 "(Window > Package Manager > Unity Registry), puis relance UniQuest > 1. La carte marche quand même.");
                return null;
            }
            if (File.Exists(prefabPath)) AssetDatabase.DeleteAsset(prefabPath);

            var root = new GameObject(PaletteName);
            root.AddComponent<Grid>().cellSize = new Vector3(1f, 1f, 0f);
            var layer = new GameObject("Layer1");
            layer.transform.SetParent(root.transform, false);
            layer.AddComponent<Tilemap>();
            layer.AddComponent<TilemapRenderer>();
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            UnityEngine.Object.DestroyImmediate(root);

            var settings = ScriptableObject.CreateInstance(settingsType);
            settings.name = "Palette Settings";
            AssetDatabase.AddObjectToAsset(settings, prefabPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(prefabPath);
            return AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        }

        private static Type FindType(string fullName)
        {
            return AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(fullName, false)).FirstOrDefault(t => t != null);
        }

        // Crée la palette (par réflexion)
        private static GameObject CreatePaletteAsset(string folder, string name)
        {
            Type utility = AppDomain.CurrentDomain.GetAssemblies()
                .Select(a => a.GetType("UnityEditor.Tilemaps.GridPaletteUtility", false))
                .FirstOrDefault(t => t != null);
            if (utility == null) return null;

            var method = utility.GetMethods(BindingFlags.Public | BindingFlags.Static)
                .Where(m => m.Name == "CreateNewPalette" && m.ReturnType == typeof(GameObject))
                .OrderBy(m => m.GetParameters().Length)
                .FirstOrDefault();
            if (method == null) return null;

            var parameters = method.GetParameters();
            var args = new object[parameters.Length];
            int strings = 0, vectors = 0;
            for (int i = 0; i < parameters.Length; i++)
            {
                var type = parameters[i].ParameterType;
                if (type == typeof(string)) {
                    if (strings++ == 0)
                    {
                        args[i] = folder;
                    }
                    else
                    {
                        args[i] = name;
                    }
                }
                else if (type == typeof(Vector3)) {
                    if (vectors++ == 0)
                    {
                        args[i] = new Vector3(1, 1, 0);
                    }
                    else
                    {
                        args[i] = new Vector3(0, 0, 1);
                    }
                }
                else if (type == typeof(GridLayout.CellLayout)) args[i] = GridLayout.CellLayout.Rectangle;
                else if (type == typeof(GridLayout.CellSwizzle)) args[i] = GridLayout.CellSwizzle.XYZ;
                else if (type.IsEnum)
                {
                    var names = Enum.GetNames(type);
                    string pick;
                    if (names.Contains("Automatic"))
                    {
                        pick = "Automatic";
                    }
                    else
                    {
                        if (names.Contains("Default"))
                        {
                            pick = "Default";
                        }
                        else
                        {
                            pick = names[0];
                        }
                    }
                    args[i] = Enum.Parse(type, pick);
                }
                else {
                    if (parameters[i].HasDefaultValue)
                    {
                        args[i] = parameters[i].DefaultValue;
                    }
                    else
                    {
                        if (type.IsValueType)
                        {
                            args[i] = Activator.CreateInstance(type);
                        }
                        else
                        {
                            args[i] = null;
                        }
                    }
                }
            }
            return method.Invoke(null, args) as GameObject;
        }
    }
}
