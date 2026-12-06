using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UniQuest.Data;
using UniQuest.UI;
using static UniQuest.EditorTools.BuilderUtil;

namespace UniQuest.EditorTools
{
    // Le générateur (menu UniQuest)
    public static class UniQuestBuilder
    {
        private const string FontTtf = Art + "/Fonts/PixelifySans.ttf";
        private const string FontAssetPath = Art + "/Fonts/PixelifySans.asset";

        [MenuItem("UniQuest/1. Générer le jeu", priority = 1)]
        public static void GenerateAll()
        {
            if (!TmpEssentialsReady()) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            try
            {
                PaintedMap.Capture();
                Progress("Import des sprites", 0.05f);
                ImportArt();

                Progress("Fiches de données", 0.2f);
                var content = ContentRefs.CreateOrLoad();

                Progress("Police, thème, palette", 0.3f);
                LoadKit();
                var palette = CreatePalette();
                TileBuilder.CreateTiles(palette);

                Progress("Prefabs de l'UI", 0.4f);
                EnsureFolder(SceneDir);
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                UIPrefabs.BuildAll();

                Progress("Scène MainMenu", 0.55f);
                SceneBuilders.BuildMainMenu();
                Progress("Scène Fight", 0.7f);
                SceneBuilders.BuildFight(content);
                Progress("Scène Overworld (la carte)", 0.8f);
                SceneBuilders.BuildOverworld(content, palette);

                Progress("Build Profile", 0.95f);
                EditorBuildSettings.scenes = new[]
                {
                    new EditorBuildSettingsScene(SceneDir + "/MainMenu.unity", true),
                    new EditorBuildSettingsScene(SceneDir + "/Overworld.unity", true),
                    new EditorBuildSettingsScene(SceneDir + "/Fight.unity", true),
                };
                AssetDatabase.SaveAssets();
                EditorSceneManager.OpenScene(SceneDir + "/MainMenu.unity");

                EditorUtility.DisplayDialog("UniQuest",
                    "Le jeu est généré !\n\n" +
                    "• Scènes : Assets/Game/Scenes (MainMenu, Overworld, Fight)\n" +
                    "• Données : Assets/Game/Data (modifiables dans l'Inspector)\n\n" +
                    "Appuie sur Play pour jouer depuis le menu principal.", "Super");
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                EditorUtility.DisplayDialog("UniQuest", "La génération a échoué :\n" + e.Message +
                                            "\n\nLe détail est dans la Console.", "OK");
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }

        [MenuItem("UniQuest/2. Reconstruire les tuiles de la carte", priority = 2)]
        public static void RebuildMapTiles()
        {
            var map = UnityEngine.Object.FindFirstObjectByType<UniQuest.Game.OverworldMap>();
            if (map == null)
            {
                EditorUtility.DisplayDialog("UniQuest", "Ouvre d'abord la scène Overworld.", "OK");
                return;
            }
            if (map.Palette != null) TileBuilder.CreateTiles(map.Palette);
            map.BuildVisuals();
            EditorSceneManager.MarkSceneDirty(map.gameObject.scene);
        }

        [MenuItem("UniQuest/3. Ouvrir le dossier des sauvegardes", priority = 20)]
        public static void OpenSaveFolder()
        {
            EditorUtility.RevealInFinder(Application.persistentDataPath + "/");
        }

        [MenuItem("UniQuest/4. Effacer toutes les sauvegardes", priority = 21)]
        public static void DeleteSaves()
        {
            if (!EditorUtility.DisplayDialog("UniQuest", "Effacer les 3 emplacements de sauvegarde ?", "Effacer", "Annuler")) return;
            foreach (var f in Directory.GetFiles(Application.persistentDataPath, "uniquest_save_*.json")) File.Delete(f);
            PlayerPrefs.DeleteKey("UniQuest.LastSlot");
        }

        private static void Progress(string step, float t)
        {
            EditorUtility.DisplayProgressBar("UniQuest", step, t);
        }

        // TMP Essentials importés ?
        private static bool TmpEssentialsReady()
        {
            if (Resources.Load<TMP_Settings>("TMP Settings") != null) return true;
            EditorUtility.DisplayDialog("UniQuest",
                "TextMeshPro n'est pas encore installé dans ce projet.\n\n" +
                "Une fenêtre va s'ouvrir : clique sur « Import TMP Essentials », " +
                "puis relance UniQuest > 1. Générer le jeu.", "OK");
            EditorApplication.ExecuteMenuItem("Window/TextMeshPro/Import TMP Essential Resources");
            return false;
        }

        private static void ImportArt()
        {
            EnsureTag(UniQuest.Gameplay.CombatTrigger.EnemyTag);
            ConfigureFolder(Art + "/Tiles", 16);
            ConfigureFolder(Art + "/PixelQuest/Tiles", 32);
            ConfigureFolder(Art + "/PixelQuest/Grands", 64);
            ConfigureSprite(Art + "/PixelQuest/Collision.png", 32);
            ConfigureFolder(Art + "/Items", 16);
            ConfigureFolder(Art + "/Characters", 40);
            ConfigureFolder(Art + "/Enemies", 40);
            ConfigureFolder(Art + "/Backgrounds", 100);
            ConfigureFolder(Art + "/Originaux", 40);
            ConfigureFolder(Art + "/UI", 100);
            ConfigureSprite(Art + "/UI/Panel.png", 100, new Vector4(8, 8, 8, 8));
            ConfigureSprite(Art + "/UI/Highlight.png", 100, new Vector4(6, 4, 6, 4));
            ConfigureSprite(Art + "/UI/BarBack.png", 100, new Vector4(4, 4, 4, 4));
            ConfigureSprite(Art + "/UI/FFWindow.png", 100, new Vector4(6, 6, 6, 6));
        }

        private static void LoadKit()
        {
            EnsureFolder(DataDir);
            UIKit.Theme = CreateOrLoad(ScriptableObject.CreateInstance<UITheme>(), DataDir + "/UITheme.asset");
            UIKit.Font = CreatePixelFont();
            UIKit.Panel = LoadSprite(Art + "/UI/Panel.png");
            UIKit.Highlight = LoadSprite(Art + "/UI/Highlight.png");
            UIKit.BarBack = LoadSprite(Art + "/UI/BarBack.png");
            UIKit.White = LoadSprite(Art + "/UI/White.png");
            UIKit.Cursor = LoadSprite(Art + "/UI/Menu_Cursor.png");
            UIKit.Arrow = LoadSprite(Art + "/UI/ContinueArrow.png");
        }

        // Police pixel pour TextMeshPro
        private static TMP_FontAsset CreatePixelFont()
        {
            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
            if (existing != null) return existing;

            try
            {
                var ttf = AssetDatabase.LoadAssetAtPath<Font>(FontTtf);
                if (ttf == null) return TMP_Settings.defaultFontAsset;

                var fa = TMP_FontAsset.CreateFontAsset(ttf, 48, 6, GlyphRenderMode.SDFAA, 1024, 1024,
                                                       AtlasPopulationMode.Dynamic, true);
                fa.name = "PixelifySans";
                AssetDatabase.CreateAsset(fa, FontAssetPath);
                if (fa.atlasTextures != null && fa.atlasTextures.Length > 0 && fa.atlasTextures[0] != null)
                {
                    fa.atlasTextures[0].name = "PixelifySans Atlas";
                    AssetDatabase.AddObjectToAsset(fa.atlasTextures[0], fa);
                }
                if (fa.material != null)
                {
                    fa.material.name = "PixelifySans Material";
                    AssetDatabase.AddObjectToAsset(fa.material, fa);
                }
                fa.TryAddCharacters("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789" +
                                    "àâäçéèêëîïôöùûüÿœÀÂÇÉÈÊËÎÏÔÙÛŒ.,;:!?'\"«»()[]/+-×·…%° ");
                EditorUtility.SetDirty(fa);
                AssetDatabase.SaveAssets();
                return fa;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[UniQuest] Police pixel non créée (" + e.Message + "), police par défaut utilisée.");
                return TMP_Settings.defaultFontAsset;
            }
        }

        private const int PaletteVersion = 3;
        private const string PQ = Art + "/PixelQuest/Tiles";

        // Crée la palette de tuiles
        private static TilePalette CreatePalette()
        {
            const string path = DataDir + "/TilePalette.asset";
            var palette = AssetDatabase.LoadAssetAtPath<TilePalette>(path);
            if (palette != null && palette.version >= PaletteVersion && palette.rules != null && palette.rules.Length > 0)
                return palette;
            if (System.IO.File.Exists(path)) AssetDatabase.DeleteAsset(path);

            Func<string, Sprite> t = n => LoadSprite(Art + "/Tiles/" + n + ".png");
            Func<string, Sprite> pq = n => LoadSprite(PQ + "/" + n + ".png");
            palette = ScriptableObject.CreateInstance<TilePalette>();
            palette.tileSize = 32;
            palette.version = PaletteVersion;
            palette.rules = new[]
            {
                Rule(".", "Herbe", pq("Grass/DarkGrassBase_2"), true, false).WithEdges(Edges("Grass"), "\"*"),
                Rule(",", "Chemin", pq("Sand/DarkSandBase_3"), true, false),
                Rule("\"", "Hautes herbes", pq("Decorations/TallGrass"), true, true),
                Rule("*", "Fleurs", pq("Decorations/Flowers_Overlay"), true, false, "."),
                Rule("T", "Arbre", LoadSprite(Art + "/PixelQuest/Grands/Tree.png"), false, false, "."),
                Rule("Y", "Arbre mort", t("DeadTree"), false, false, "."),
                Rule("~", "Eau", pq("Water/DarkWaterBase_2"), false, false).WithEdges(Edges("Water"), "="),
                Rule("=", "Pont", t("Bridge"), true, false),
                Rule("s", "Marais", t("Swamp"), true, false),
                Rule("r", "Roseaux", t("Reeds"), true, true),
                Rule("f", "Chair", t("Flesh"), true, false),
                Rule("p", "Pustules", t("FleshPustules"), true, true),
                Rule("X", "Paroi de chair", t("FleshWall"), false, false),
                Rule("H", "Mur", pq("Walls/StoneWallBase_1"), false, false),
                Rule("R", "Toit", t("Roof"), false, false),
                Rule("D", "Porte", t("Door"), false, false),
                Rule("F", "Barrière", t("Fence"), false, false, "."),
                Rule("#", "Rocher", pq("Stone/DarkStoneBase_2"), false, false).WithEdges(Edges("Stone"), ""),
            };
            AssetDatabase.CreateAsset(palette, path);
            AssetDatabase.SaveAssets();
            return AssetDatabase.LoadAssetAtPath<TilePalette>(path) ?? palette;
        }

        // Tuiles de bords d'une famille
        private static Sprite[] Edges(string family)
        {
            Dictionary<int, string> names;
            if (family == "Grass")
                names = new Dictionary<int, string>
                {
                    { 1, "Side_2" }, { 2, "Side_3" }, { 4, "Side_4" }, { 8, "Side_1" },
                    { 3, "DoubleSide_4" }, { 6, "DoubleSide_3" }, { 12, "DoubleSide_2" }, { 9, "DoubleSide_1" },
                    { 7, "TripleSide_2" }, { 11, "TripleSide_1" }, { 13, "TripleSide_4" }, { 14, "TripleSide_3" },
                    { 15, "AllSide_1" },
                };
            else
                names = new Dictionary<int, string>
                {
                    { 1, "Side_1" }, { 2, "Side_2" }, { 4, "Side_3" }, { 8, "Side_4" },
                    { 3, "DoubleSide_1" }, { 6, "DoubleSide_2" }, { 12, "DoubleSide_3" }, { 9, "DoubleSide_4" },
                    { 7, "TripleSide_2" }, { 11, "TripleSide_1" }, { 13, "TripleSide_4" }, { 14, "TripleSide_3" },
                    { 15, "AllSide_1" },
                };
            var result = new Sprite[16];
            foreach (var kv in names)
                result[kv.Key] = LoadSprite($"{PQ}/{family}/Dark{family}{kv.Value}.png");
            return result;
        }

        private static TileRule Rule(string symbol, string label, Sprite sprite, bool walkable, bool encounters,
                                     string ground = "", params Sprite[] variants)
        {
            return new TileRule
            {
                symbol = symbol, label = label, sprite = sprite, walkable = walkable,
                encounters = encounters, groundSymbol = ground, variants = variants ?? new Sprite[0],
            };
        }
    }
}
