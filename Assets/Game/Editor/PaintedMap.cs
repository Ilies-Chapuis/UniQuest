using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;
using UniQuest.Game;
using static UniQuest.EditorTools.BuilderUtil;

namespace UniQuest.EditorTools
{
    // Carte peinte à la main : gardée d'une génération à l'autre
    public static class PaintedMap
    {
        private const string PrefabPath = PrefabDir + "/CartePeinte.prefab";
        private static string ScenePath
        {
            get { return SceneDir + "/" + SceneNames.Overworld + ".unity"; }
        }

        private static bool keep;

        // Avant la génération : copie la Grille si la carte est peinte à la main
        public static void Capture()
        {
            keep = false;
            if (!File.Exists(ScenePath)) return;
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var map = Object.FindFirstObjectByType<OverworldMap>();
            Transform grid = null;
            if (map != null)
            {
                grid = map.transform.Find("Grille");
            }
            if (map == null || !map.PaintedByHand || grid == null) return;

            EnsureFolder(PrefabDir);
            PrefabUtility.SaveAsPrefabAsset(grid.gameObject, PrefabPath);
            keep = true;
            Debug.Log("[UniQuest] Carte peinte à la main conservée.");
        }

        // Pendant la génération : remet la Grille peinte
        public static bool Restore(OverworldMap map)
        {
            if (!keep) return false;
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (prefab == null) return false;

            var grid = (GameObject)PrefabUtility.InstantiatePrefab(prefab, map.transform);
            PrefabUtility.UnpackPrefabInstance(grid, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            grid.name = "Grille";
            map.PaintedByHand = true;
            ShowCollisions(map, false);
            return true;
        }

        [MenuItem("UniQuest/Carte/Peindre la carte à la main", priority = 30)]
        public static void SwitchToPainted()
        {
            var map = OpenMap();
            if (map == null) return;
            map.PaintedByHand = true;
            ShowCollisions(map, true);
            Save(map);
            EditorApplication.ExecuteMenuItem("Window/2D/Tile Palette");
            EditorUtility.DisplayDialog("UniQuest",
                "La carte est maintenant peinte à la main : « Générer le jeu » ne la repeindra plus.\n\n" +
                "• Peins dans « Grille > Sol » (terrain) et « Grille > Décor » (arbres, herbes...).\n" +
                "• Chaque obstacle doit AUSSI avoir la tuile Collision sur « Grille > Collisions » (cases rouges).\n" +
                "• Reste dans les limites de la carte actuelle.\n" +
                "• Enregistre la scène (Ctrl+S) avant de relancer « Générer le jeu ».", "OK");
        }

        [MenuItem("UniQuest/Carte/Revenir à la carte en texte (WorldData)", priority = 31)]
        public static void SwitchToText()
        {
            if (!EditorUtility.DisplayDialog("UniQuest", "Repeindre la carte depuis WorldData.cs ?\nLa peinture à la main sera perdue.", "Repeindre", "Annuler")) return;
            var map = OpenMap();
            if (map == null) return;
            map.PaintedByHand = false;
            map.BuildVisuals();
            Save(map);
            AssetDatabase.DeleteAsset(PrefabPath);
        }

        [MenuItem("UniQuest/Carte/Afficher ou masquer les collisions", priority = 32)]
        public static void ToggleCollisions()
        {
            var map = Object.FindFirstObjectByType<OverworldMap>();
            if (map == null) { Debug.LogWarning("[UniQuest] Ouvre d'abord la scène Overworld."); return; }
            var r = CollisionRenderer(map);
            if (r != null) { ShowCollisions(map, !r.enabled); EditorSceneManager.MarkSceneDirty(map.gameObject.scene); }
        }

        private static OverworldMap OpenMap()
        {
            if (!File.Exists(ScenePath)) { Debug.LogWarning("[UniQuest] Lance d'abord UniQuest > 1. Générer le jeu."); return null; }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return null;
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            return Object.FindFirstObjectByType<OverworldMap>();
        }

        private static void Save(OverworldMap map)
        {
            EditorUtility.SetDirty(map);
            EditorSceneManager.MarkSceneDirty(map.gameObject.scene);
            EditorSceneManager.SaveScene(map.gameObject.scene);
        }

        private static TilemapRenderer CollisionRenderer(OverworldMap map)
        {
            var t = map.transform.Find("Grille/Collisions");
            if (t != null)
            {
                return t.GetComponent<TilemapRenderer>();
            }
            else
            {
                return null;
            }
        }

        // Cases rouges visibles dans l'éditeur (cachées en jeu)
        private static void ShowCollisions(OverworldMap map, bool visible)
        {
            var r = CollisionRenderer(map);
            if (r == null) return;
            r.enabled = visible;
            r.sortingOrder = 50;
            var tm = r.GetComponent<Tilemap>();
            if (tm != null) tm.color = new Color(1f, 0.2f, 0.2f, 0.45f);
        }
    }
}
