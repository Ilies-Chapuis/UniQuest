using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UniQuest.Data;
using UniQuest.Game;
using UniQuest.UI;
using static UniQuest.EditorTools.BuilderUtil;

namespace UniQuest.EditorTools
{
    // Construit les trois scènes du jeu
    public static class SceneBuilders
    {
        private static UITheme Theme
        {
            get { return UIKit.Theme; }
        }

        private static void NewScene()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        private static void SaveScene(string name)
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            EditorSceneManager.SaveScene(scene, $"{SceneDir}/{name}.unity");
        }

        private static Camera MakeCamera(bool orthographic, float size)
        {
            var go = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            go.tag = "MainCamera";
            var cam = go.GetComponent<Camera>();
            cam.orthographic = orthographic;
            cam.orthographicSize = size;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color32(0x0C, 0x06, 0x0E, 0xFF);
            go.transform.position = new Vector3(0, 0, -10);
            return cam;
        }

        private static TextMeshProUGUI Hint(Transform canvas, string text, float x = 0, float y = 8)
        {
            var t = UIKit.Text(canvas, "Hint", text, 13, TextAlignmentOptions.Center, Theme.textMuted);
            UIKit.Place(t.rectTransform, 0.5f, 0f, 0.5f, 0f, x, y, 700, 20);
            return t;
        }

        public static void BuildMainMenu()
        {
            NewScene();
            MakeCamera(true, 5);
            UIKit.EventSystem();
            var canvas = UIKit.Canvas("Canvas").transform;

            var bg = UIKit.Image(canvas, "Background", LoadSprite(Art + "/Backgrounds/MainMenu_Background.png"), Color.white);
            UIKit.Fill(bg.rectTransform);
            var title = UIKit.Image(canvas, "Title", LoadSprite(Art + "/UI/Title_UniQuest.png"), Color.white);
            UIKit.Place(title.rectTransform, 0.5f, 1f, 0.5f, 1f, 0, -26, 452, 108);
            title.preserveAspect = true;

            var panel = UIKit.PanelBox(canvas, "MainMenu");
            UIKit.Place(panel.rectTransform, 0.5f, 0.5f, 0.5f, 0.5f, 0, -60, 300, 176);
            var list = UIKit.Rect("Buttons", panel.transform);
            UIKit.Fill(list, 34, 16, 18, 16);
            UIKit.VerticalList(list, 4);
            var newGame = UIKit.MenuButton(list, "NewGame", "Nouvelle partie", 32, 20);
            var cont = UIKit.MenuButton(list, "Continue", "Continuer", 32, 20);
            var load = UIKit.MenuButton(list, "Load", "Charger", 32, 20);
            var quit = UIKit.MenuButton(list, "Quit", "Quitter", 32, 20);

            var seedBox = UIKit.PanelBox(canvas, "SeedBox");
            UIKit.Place(seedBox.rectTransform, 0.5f, 0.5f, 0.5f, 0.5f, 0, -172, 300, 40);
            var seedLabel = UIKit.Text(seedBox.transform, "Label", "Seed :", 16, TextAlignmentOptions.MidlineLeft, Theme.textMuted);
            UIKit.Place(seedLabel.rectTransform, 0f, 0.5f, 0f, 0.5f, 16, 0, 70, 26);
            var seedInput = SeedInput(seedBox.transform);

            Hint(canvas, "Flèches : naviguer · Entrée : valider · Échap : retour");

            var confirm = UIPrefabs.Confirm(canvas);
            var toast = UIPrefabs.Toast(canvas);
            var saveMenu = UIPrefabs.SaveMenu(canvas, confirm, toast);
            UIKit.Place((RectTransform)saveMenu.transform, 0.5f, 0.5f, 0.5f, 0.5f, 0, -40, 700, 330);

            var menu = panel.gameObject.AddComponent<MainMenu>();
            Set(menu, "newGameButton", newGame);
            Set(menu, "continueButton", cont);
            Set(menu, "loadButton", load);
            Set(menu, "quitButton", quit);
            Set(menu, "saveMenu", saveMenu);
            Set(menu, "firstScene", SceneNames.Overworld);
            Set(menu, "seedInput", seedInput);

            confirm.transform.SetAsLastSibling();
            toast.transform.SetAsLastSibling();
            UIKit.SelectionCursor(canvas);
            SaveScene(SceneNames.MainMenu);
        }

        private static TMP_InputField SeedInput(Transform parent)
        {
            var field = UIKit.Image(parent, "SeedInput", UIKit.BarBack, Color.white, sliced: true, raycast: true);
            UIKit.Place(field.rectTransform, 0f, 0.5f, 0f, 0.5f, 84, 0, 196, 26);
            var area = UIKit.Rect("Text Area", field.transform);
            UIKit.Fill(area, 8, 2, 8, 2);
            area.gameObject.AddComponent<RectMask2D>();
            var placeholder = UIKit.Text(area, "Placeholder", "au hasard", 16, TextAlignmentOptions.MidlineLeft, Theme.textDisabled);
            UIKit.Fill(placeholder.rectTransform);
            placeholder.textWrappingMode = TextWrappingModes.NoWrap;
            var text = UIKit.Text(area, "Text", "", 16, TextAlignmentOptions.MidlineLeft);
            UIKit.Fill(text.rectTransform);
            text.textWrappingMode = TextWrappingModes.NoWrap;

            var input = field.gameObject.AddComponent<TMP_InputField>();
            input.textViewport = area;
            input.textComponent = text;
            input.placeholder = placeholder;
            input.contentType = TMP_InputField.ContentType.IntegerNumber;
            input.characterLimit = 9;
            input.targetGraphic = field;
            var nav = input.navigation;
            nav.mode = Navigation.Mode.None;
            input.navigation = nav;
            return input;
        }

        // Fenêtre bleue façon FF
        private static Image Window(Transform parent, string name, float x, float y, float w, float h)
        {
            var img = UIKit.Image(parent, name, LoadSprite(Art + "/UI/FFWindow.png"), Color.white, sliced: true, raycast: true);
            UIKit.Place(img.rectTransform, 0f, 0f, 0f, 0f, x, y, w, h);
            return img;
        }

        // Scène de combat façon FF
        public static void BuildFight(ContentRefs content)
        {
            NewScene();
            MakeCamera(true, 5);
            UIKit.EventSystem();

            var manager = new GameObject("FightManager").AddComponent<FightManager>();
            Set(manager, "testEnemy", content.Enemy("larve"));
            var fightUI = new GameObject("FightUI").AddComponent<FightUI>();

            var canvas = UIKit.Canvas("Canvas").transform;

            var bg = UIKit.Image(canvas, "Background", LoadSprite(Art + "/Backgrounds/FightBackground_FF.png"), Color.white);
            UIKit.Fill(bg.rectTransform);

            var enemyRoot = UIKit.Rect("Enemies", canvas);
            UIKit.Fill(enemyRoot);
            var enemySlots = new Object[3];
            for (int i = 0; i < 3; i++)
                enemySlots[i] = Battler(enemyRoot, "Enemy" + (i + 1), 1, 250, 196, 192, 192, mirror: true, stayWhenKO: false, scale: 4, eliteScale: 5);
            var formation = enemyRoot.gameObject.AddComponent<EnemyFormation>();
            Set(formation, "slots", enemySlots);

            var lineupRoot = UIKit.Rect("Party", canvas);
            UIKit.Fill(lineupRoot);
            Vector2[] spots =
            {
                new Vector2(736, 318), new Vector2(846, 306),
                new Vector2(712, 240), new Vector2(822, 228),
                new Vector2(688, 162), new Vector2(798, 150),
            };
            var views = new Object[spots.Length];
            for (int i = 0; i < spots.Length; i++)
                views[i] = Battler(lineupRoot, "Member" + (i + 1), -1, spots[i].x, spots[i].y, 128, 128, mirror: true, stayWhenKO: true, scale: 2, eliteScale: 2);
            var lineup = lineupRoot.gameObject.AddComponent<PartyLineup>();
            Set(lineup, "slots", views);

            var enemyWin = Window(canvas, "EnemyWindow", 8, 8, 270, 140);
            var enemyRows = new Object[3];
            for (int i = 0; i < 3; i++)
            {
                var row = UIKit.Rect("EnemyRow" + (i + 1), enemyWin.transform);
                UIKit.Place(row, 0f, 1f, 0f, 1f, 10, -10 - i * 40, 250, 40);
                var name = UIKit.Text(row, "Name", "", 15, TextAlignmentOptions.MidlineLeft, Color.white);
                UIKit.Place(name.rectTransform, 0f, 1f, 0f, 1f, 8, 0, 170, 18);
                var badge = UIKit.Text(row, "EliteBadge", "ÉVOLUÉ", 11, TextAlignmentOptions.MidlineRight, new Color32(0xFF, 0x70, 0x70, 0xFF));
                UIKit.Place(badge.rectTransform, 1f, 1f, 1f, 1f, -6, 0, 70, 18);
                badge.gameObject.SetActive(false);
                var hp = UIKit.BarRow(row, "PV", StatBar.BarKind.Health, -20, 226, 8, false);
                var hud = row.gameObject.AddComponent<CharacterHUD>();
                Set(hud, "nameText", name);
                Set(hud, "hpBar", hp);
                Set(hud, "eliteBadge", badge.gameObject);
                enemyRows[i] = hud;
            }

            var partyWin = Window(canvas, "PartyWindow", 286, 8, 666, 140);
            var rows = new Object[6];
            var highlights = new Object[6];
            for (int i = 0; i < 6; i++)
            {
                float y = -10 - i * 20;
                var row = UIKit.Rect("Row" + (i + 1), partyWin.transform);
                UIKit.Place(row, 0f, 1f, 0f, 1f, 8, y, 650, 20);
                var hl = UIKit.Image(row, "Highlight", UIKit.White, new Color(1f, 1f, 1f, 0.16f));
                UIKit.Fill(hl.rectTransform);
                var arrow = UIKit.Text(hl.transform, "Arrow", ">", 12, TextAlignmentOptions.MidlineLeft, Theme.accent);
                UIKit.Place(arrow.rectTransform, 0f, 0.5f, 0f, 0.5f, 4, 0, 16, 18);
                hl.gameObject.SetActive(false);
                var name = UIKit.Text(row, "Name", "", 15, TextAlignmentOptions.MidlineLeft, Color.white);
                UIKit.Place(name.rectTransform, 0f, 0.5f, 0f, 0.5f, 22, 0, 140, 18);
                var hpZone = UIKit.Rect("HP", row);
                UIKit.Place(hpZone, 0f, 0.5f, 0f, 0.5f, 160, 0, 260, 18);
                var hp = UIKit.BarRow(hpZone, "PV", StatBar.BarKind.Health, -1, 250, 9, true);
                var mpZone = UIKit.Rect("MP", row);
                UIKit.Place(mpZone, 0f, 0.5f, 0f, 0.5f, 420, 0, 230, 18);
                var mp = UIKit.BarRow(mpZone, "PM", StatBar.BarKind.Mana, -1, 210, 9, true);
                var hud = row.gameObject.AddComponent<CharacterHUD>();
                Set(hud, "nameText", name);
                Set(hud, "hpBar", hp);
                Set(hud, "mpBar", mp);
                rows[i] = hud;
                highlights[i] = hl.gameObject;
            }

            var logBox = Window(canvas, "LogBox", 120, 462, 720, 70);
            var msg = UIKit.Text(logBox.transform, "Message", "", 18, TextAlignmentOptions.TopLeft, Color.white);
            UIKit.Fill(msg.rectTransform, 18, 12, 18, 22);
            var typewriter = msg.gameObject.AddComponent<TypewriterText>();
            var arrowNext = ContinueArrow(logBox.transform);
            var controls = UIKit.Text(logBox.transform, "Controls", "Flèches : choisir · Entrée : valider · Échap : retour", 11,
                                      TextAlignmentOptions.MidlineLeft, new Color32(0xB8, 0xC4, 0xFF, 0xFF));
            UIKit.Place(controls.rectTransform, 0f, 0f, 0f, 0f, 18, 4, 560, 16);
            var log = logBox.gameObject.AddComponent<FightLog>();
            Set(log, "text", typewriter);
            Set(log, "continueIndicator", arrowNext);
            Set(log, "controlsHint", controls.gameObject);

            var actionBox = Window(canvas, "ActionMenu", 8, 8, 190, 196);
            var list = UIKit.Rect("List", actionBox.transform);
            UIKit.Fill(list, 30, 12, 10, 12);
            UIKit.VerticalList(list, 2);
            var bAttack = UIKit.MenuButton(list, "Attack", "Attaque", 32, 19);
            var bMagic = UIKit.MenuButton(list, "Magic", "Magie", 32, 19);
            var bItem = UIKit.MenuButton(list, "Item", "Objet", 32, 19);
            var bTeam = UIKit.MenuButton(list, "Team", "Équipe", 32, 19);
            var bFlee = UIKit.MenuButton(list, "Flee", "Fuir", 32, 19);
            var actionMenu = actionBox.gameObject.AddComponent<ActionMenu>();
            Set(actionMenu, "attackButton", bAttack);
            Set(actionMenu, "magicButton", bMagic);
            Set(actionMenu, "itemButton", bItem);
            Set(actionMenu, "teamButton", bTeam);
            Set(actionMenu, "fleeButton", bFlee);
            Set(actionMenu, "columns", 1);
            actionBox.gameObject.SetActive(false);

            var attackMenu = AttackMenu(canvas);
            var itemMenu = ItemMenu(canvas);

            var targetBox = Window(canvas, "TargetMenu", 8, 8, 270, 140);
            var targetTitle = UIKit.Text(targetBox.transform, "Title", "Cible ?", 12, TextAlignmentOptions.MidlineLeft, new Color32(0xB8, 0xC4, 0xFF, 0xFF));
            UIKit.Place(targetTitle.rectTransform, 0f, 1f, 0f, 1f, 30, -6, 200, 16);
            var targetList = UIKit.Rect("List", targetBox.transform);
            UIKit.Fill(targetList, 30, 24, 10, 10);
            UIKit.VerticalList(targetList, 2);
            var targetButtons = new Object[3];
            var targetLabels = new Object[3];
            for (int i = 0; i < 3; i++)
            {
                var b = UIKit.MenuButton(targetList, "Target" + (i + 1), "Ennemi", 30, 17);
                targetButtons[i] = b;
                targetLabels[i] = b.GetComponentInChildren<TextMeshProUGUI>();
            }
            var pointer = UIKit.Text(canvas, "TargetPointer", "v", 26, TextAlignmentOptions.Center, Theme.accent);
            UIKit.Place(pointer.rectTransform, 0.5f, 0.5f, 0.5f, 0f, 0, 0, 40, 30);
            pointer.raycastTarget = false;
            pointer.gameObject.SetActive(false);
            var targetMenu = targetBox.gameObject.AddComponent<TargetMenu>();
            Set(targetMenu, "buttons", targetButtons);
            Set(targetMenu, "labels", targetLabels);
            Set(targetMenu, "pointer", pointer.rectTransform);
            targetBox.gameObject.SetActive(false);

            var partySelect = UIPrefabs.PartySelect(canvas);
            var gameOver = GameOver(canvas);

            var popupRoot = UIKit.Rect("Popups", canvas);
            UIKit.Fill(popupRoot);
            var popupTemplate = UIKit.Text(popupRoot, "PopupTemplate", "0", 30, TextAlignmentOptions.Center, Color.white);
            UIKit.Place(popupTemplate.rectTransform, 0.5f, 0.5f, 0.5f, 0.5f, 0, 0, 160, 40);
            popupTemplate.outlineWidth = 0.25f;
            popupTemplate.outlineColor = new Color32(0x10, 0x08, 0x18, 0xFF);
            popupTemplate.raycastTarget = false;
            popupTemplate.gameObject.SetActive(false);
            var popups = popupRoot.gameObject.AddComponent<DamagePopup>();
            Set(popups, "template", popupTemplate);

            Set(fightUI, "partyRows", rows);
            Set(fightUI, "rowHighlights", highlights);
            Set(fightUI, "enemyRows", enemyRows);
            Set(fightUI, "lineup", lineup);
            Set(fightUI, "enemies", formation);
            Set(fightUI, "targetMenu", targetMenu);
            Set(fightUI, "popups", popups);
            Set(fightUI, "log", log);
            Set(fightUI, "actionMenu", actionMenu);
            Set(fightUI, "attackMenu", attackMenu);
            Set(fightUI, "itemMenu", itemMenu);
            Set(fightUI, "partySelect", partySelect);
            Set(fightUI, "gameOverScreen", gameOver);
            Set(fightUI, "backgroundTint", bg);

            partySelect.transform.SetAsLastSibling();
            gameOver.transform.SetAsLastSibling();
            UIKit.SelectionCursor(canvas);
            SaveScene(SceneNames.Fight);
        }

        private static BattlerView Battler(Transform parent, string name, int facing, float x, float y, float w, float h,
                                           bool mirror, bool stayWhenKO, int scale, int eliteScale)
        {
            var img = UIKit.Image(parent, name, null, Color.white);
            UIKit.Place(img.rectTransform, 0f, 0f, 0.5f, 0f, x, y, w, h);
            img.preserveAspect = true;
            var view = img.gameObject.AddComponent<BattlerView>();
            Set(view, "facing", facing);
            Set(view, "pixelScale", scale);
            Set(view, "elitePixelScale", eliteScale);
            Set(view, "mirror", mirror);
            Set(view, "stayWhenKO", stayWhenKO);
            return view;
        }

        // Libellé + valeur
        private static TextMeshProUGUI Stat(Transform parent, string label, float x, float y, float labelW, float valueW, float size)
        {
            var l = UIKit.Text(parent, label, label, size, TextAlignmentOptions.MidlineLeft, Theme.textMuted);
            UIKit.Place(l.rectTransform, 0f, 1f, 0f, 1f, x, y, labelW, 20);
            var v = UIKit.Text(parent, label + "Value", "", size + 2, TextAlignmentOptions.MidlineRight);
            UIKit.Place(v.rectTransform, 0f, 1f, 0f, 1f, x + labelW, y, valueW, 20);
            return v;
        }

        private static GameObject ContinueArrow(Transform parent)
        {
            var a = UIKit.Image(parent, "Continue", UIKit.Arrow, Color.white);
            UIKit.Place(a.rectTransform, 1f, 0f, 1f, 0f, -16, 12, 14, 10);
            a.gameObject.SetActive(false);
            return a.gameObject;
        }

        private static AttackMenu AttackMenu(Transform canvas)
        {
            var box = UIKit.PanelBox(canvas, "AttackMenu");
            UIKit.Place(box.rectTransform, 0f, 0f, 0f, 0f, 12, 12, 936, 136);
            var title = UIKit.Text(box.transform, "Title", "Attaques", 14, TextAlignmentOptions.MidlineLeft, Theme.textMuted);
            UIKit.Place(title.rectTransform, 0f, 1f, 0f, 1f, 30, -8, 400, 18);
            var list = UIKit.Rect("List", box.transform);
            UIKit.Place(list, 0f, 1f, 0f, 1f, 30, -28, 470, 96);
            UIKit.VerticalList(list, 2);

            var detail = UIKit.Rect("Detail", box.transform);
            UIKit.Place(detail, 1f, 1f, 1f, 1f, -16, -10, 380, 116);
            var dName = UIKit.Text(detail, "Name", "", 19, TextAlignmentOptions.MidlineLeft, Theme.accent);
            UIKit.Place(dName.rectTransform, 0f, 1f, 0f, 1f, 0, 0, 380, 24);
            var power = Stat(detail, "Puissance", 0, -26, 90, 70, 14);
            var acc = Stat(detail, "Précision", 0, -44, 90, 70, 14);
            var crit = Stat(detail, "Critique", 190, -26, 90, 70, 14);
            var type = Stat(detail, "Type", 190, -44, 90, 70, 14);
            var desc = UIKit.Text(detail, "Description", "", 13, TextAlignmentOptions.TopLeft, Theme.textMuted);
            UIKit.Place(desc.rectTransform, 0f, 1f, 0f, 1f, 0, -66, 380, 48);

            var menu = box.gameObject.AddComponent<AttackMenu>();
            Set(menu, "titleText", title);
            Set(menu, "listContainer", list);
            Set(menu, "attackPrefab", UIPrefabs.AttackButtonRow);
            Set(menu, "detailName", dName);
            Set(menu, "detailPower", power);
            Set(menu, "detailAccuracy", acc);
            Set(menu, "detailCrit", crit);
            Set(menu, "detailType", type);
            Set(menu, "detailDescription", desc);
            box.gameObject.SetActive(false);
            return menu;
        }

        private static FightItemMenu ItemMenu(Transform canvas)
        {
            var box = UIKit.PanelBox(canvas, "ItemMenu");
            UIKit.Place(box.rectTransform, 0f, 0f, 0f, 0f, 12, 12, 936, 136);
            var title = UIKit.Text(box.transform, "Title", "Objets", 14, TextAlignmentOptions.MidlineLeft, Theme.textMuted);
            UIKit.Place(title.rectTransform, 0f, 1f, 0f, 1f, 30, -8, 400, 18);
            var list = UIKit.Rect("List", box.transform);
            UIKit.Place(list, 0f, 1f, 0f, 1f, 30, -28, 470, 96);
            UIKit.VerticalList(list, 2);
            var desc = UIKit.Text(box.transform, "Description", "", 15, TextAlignmentOptions.TopLeft);
            UIKit.Place(desc.rectTransform, 1f, 1f, 1f, 1f, -16, -16, 380, 100);

            var menu = box.gameObject.AddComponent<FightItemMenu>();
            Set(menu, "listContainer", list);
            Set(menu, "itemPrefab", UIPrefabs.ItemRow);
            Set(menu, "descriptionText", desc);
            box.gameObject.SetActive(false);
            return menu;
        }

        private static GameOverScreen GameOver(Transform canvas)
        {
            var root = UIKit.Rect("GameOver", canvas);
            UIKit.Fill(root);
            var group = root.gameObject.AddComponent<CanvasGroup>();
            var black = UIKit.Image(root, "Black", UIKit.White, new Color32(0x0C, 0x06, 0x0E, 0xFF), raycast: true);
            UIKit.Fill(black.rectTransform);
            var art = UIKit.Image(root, "Illustration", LoadSprite(Art + "/Backgrounds/Amas_Illustration.png"), new Color(1f, 1f, 1f, 0.35f));
            UIKit.Place(art.rectTransform, 0.5f, 0.5f, 0.5f, 0.5f, 0, 30, 420, 412);
            art.preserveAspect = true;
            var title = UIKit.Text(root, "Title", "GAME OVER", 40, TextAlignmentOptions.Center, new Color32(0xC8, 0x42, 0x3F, 0xFF));
            UIKit.Place(title.rectTransform, 0.5f, 0.5f, 0.5f, 0.5f, 0, 120, 600, 50);
            var msg = UIKit.Text(root, "Message", "", 20, TextAlignmentOptions.Center);
            UIKit.Place(msg.rectTransform, 0.5f, 0.5f, 0.5f, 0.5f, 0, 50, 700, 60);
            var typewriter = msg.gameObject.AddComponent<TypewriterText>();

            var buttons = UIKit.PanelBox(root, "Buttons");
            UIKit.Place(buttons.rectTransform, 0.5f, 0.5f, 0.5f, 0.5f, 0, -80, 380, 96);
            var list = UIKit.Rect("List", buttons.transform);
            UIKit.Fill(list, 34, 14, 16, 14);
            UIKit.VerticalList(list, 4);
            var retry = UIKit.MenuButton(list, "Retry", "Reprendre la dernière sauvegarde", 30, 18);
            var menuButton = UIKit.MenuButton(list, "MainMenu", "Menu principal", 30, 18);

            var screen = root.gameObject.AddComponent<GameOverScreen>();
            Set(screen, "fadeGroup", group);
            Set(screen, "messageText", typewriter);
            Set(screen, "buttonsGroup", buttons.gameObject);
            Set(screen, "retryButton", retry);
            Set(screen, "mainMenuButton", menuButton);
            Set(screen, "mainMenuScene", SceneNames.MainMenu);
            root.gameObject.SetActive(false);
            return screen;
        }

        // Écran de fin (après la Mère-Larve)
        private static EndingScreen Ending(Transform canvas)
        {
            var root = UIKit.Rect("Ending", canvas);
            UIKit.Fill(root);
            var group = root.gameObject.AddComponent<CanvasGroup>();
            var black = UIKit.Image(root, "Black", UIKit.White, new Color32(0x0C, 0x06, 0x0E, 0xFF), raycast: true);
            UIKit.Fill(black.rectTransform);
            var title = UIKit.Text(root, "Title", "FIN", 48, TextAlignmentOptions.Center, Theme.accent);
            UIKit.Place(title.rectTransform, 0.5f, 0.5f, 0.5f, 0.5f, 0, 190, 600, 60);
            var msg = UIKit.Text(root, "Message", "", 20, TextAlignmentOptions.Center);
            UIKit.Place(msg.rectTransform, 0.5f, 0.5f, 0.5f, 0.5f, 0, 130, 700, 40);
            var typewriter = msg.gameObject.AddComponent<TypewriterText>();
            var summary = UIKit.Text(root, "Summary", "", 17, TextAlignmentOptions.Center, Theme.textMuted);
            UIKit.Place(summary.rectTransform, 0.5f, 0.5f, 0.5f, 0.5f, 0, 30, 600, 140);
            var credits = UIKit.Text(root, "Credits", "Merci d'avoir joué à UniQuest !\nUI : Melvin · Gameplay : Guillaume · Tuiles et GDD : Ilies", 14, TextAlignmentOptions.Center, Theme.textMuted);
            UIKit.Place(credits.rectTransform, 0.5f, 0f, 0.5f, 0f, 0, 40, 700, 50);

            var buttons = UIKit.PanelBox(root, "Buttons");
            UIKit.Place(buttons.rectTransform, 0.5f, 0.5f, 0.5f, 0.5f, 0, -110, 380, 96);
            var list = UIKit.Rect("List", buttons.transform);
            UIKit.Fill(list, 34, 14, 16, 14);
            UIKit.VerticalList(list, 4);
            var cont = UIKit.MenuButton(list, "Continue", "Continuer à explorer", 30, 18);
            var menuButton = UIKit.MenuButton(list, "MainMenu", "Menu principal", 30, 18);

            var screen = root.gameObject.AddComponent<EndingScreen>();
            Set(screen, "fadeGroup", group);
            Set(screen, "messageText", typewriter);
            Set(screen, "summaryText", summary);
            Set(screen, "buttonsGroup", buttons.gameObject);
            Set(screen, "continueButton", cont);
            Set(screen, "mainMenuButton", menuButton);
            Set(screen, "mainMenuScene", SceneNames.MainMenu);
            root.gameObject.SetActive(false);
            return screen;
        }

        public static void BuildOverworld(ContentRefs content, TilePalette palette)
        {
            NewScene();
            var cam = MakeCamera(true, 5.5f);
            UIKit.EventSystem();

            var world = new GameObject("World");
            var map = world.AddComponent<OverworldMap>();
            Set(map, "layoutText", WorldData.Map);
            Set(map, "palette", palette);
            Set(map, "defaultZoneName", "Village");
            SetZones(map, content);
            var start = System.Array.Find(WorldData.Entities, e => e.Kind == "start");
            Set(map, "startCell", new Vector2Int(start.X, start.Y));
            if (palette == null) palette = AssetDatabase.LoadAssetAtPath<TilePalette>(DataDir + "/TilePalette.asset");
            if (palette == null) throw new System.Exception("Palette de tuiles introuvable (Assets/Game/Data/TilePalette.asset).");
            map.Palette = palette;
            if (!PaintedMap.Restore(map)) map.BuildVisuals();
            EditorUtility.SetDirty(map);

            var player = new GameObject("Trochu");
            var body = new GameObject("Body", typeof(SpriteRenderer));
            body.transform.SetParent(player.transform, false);
            body.transform.localPosition = new Vector3(0, 0.3f, 0);
            var sr = body.GetComponent<SpriteRenderer>();
            string c = Art + "/Characters/Trochu_";
            sr.sprite = LoadSprite(c + "south.png");
            player.transform.position = map.CellToWorld(new Vector2Int(start.X, start.Y));

            var rb = player.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            var feet = player.AddComponent<BoxCollider2D>();
            feet.size = new Vector2(0.6f, 0.45f);
            feet.offset = new Vector2(0f, -0.15f);
            var pc = player.AddComponent<UniQuest.Gameplay.PlayerController>();
            pc.speed = 4.5f;
            player.AddComponent<UniQuest.Gameplay.CombatTrigger>();
            player.AddComponent<UniQuest.Gameplay.CombatReturn>();

            player.AddComponent<PlayerAppearance>().Configure(map, sr, LoadSprite(c + "south.png"), LoadSprite(c + "north.png"),
                                                              LoadSprite(c + "west.png"), LoadSprite(c + "east.png"));
            player.AddComponent<PlayerInteraction>().Configure(map);

            var entities = new GameObject("Entities").transform;
            foreach (var e in WorldData.Entities)
                if (e.Kind != "start") BuildEntity(e, entities, map, content);
            Report(entities);

            AddGlobalLight2D();

            var follow = cam.gameObject.AddComponent<UniQuest.Gameplay.CameraController>();
            follow.player = player.transform;
            follow.map = map;
            cam.transform.position = new Vector3(player.transform.position.x, player.transform.position.y, -10);

            var canvas = UIKit.Canvas("Canvas").transform;
            var hud = OverworldHUD(canvas);
            var dialogue = DialogueBox(canvas);
            var confirm = UIPrefabs.Confirm(canvas);
            var toast = UIPrefabs.Toast(canvas);
            var partySelect = UIPrefabs.PartySelect(canvas);
            var pause = PauseMenu(canvas, partySelect, confirm, toast);
            var shop = ShopMenu(canvas, toast);
            partySelect.transform.SetAsLastSibling();
            confirm.transform.SetAsLastSibling();
            toast.transform.SetAsLastSibling();
            UIKit.SelectionCursor(canvas);

            var controller = new GameObject("OverworldController").AddComponent<OverworldController>();
            controller.Configure(map, pc, dialogue, toast, hud, confirm, shop);
            var endingScreen = Ending(canvas);
            endingScreen.transform.SetAsLastSibling();
            Set(controller, "ending", endingScreen);
            var pauseController = new GameObject("PauseController").AddComponent<PauseController>();
            Set(pauseController, "pauseMenu", pause);

            SaveScene(SceneNames.Overworld);
        }

        // Lumière 2D globale (URP)
        private static void AddGlobalLight2D()
        {
            var type = System.Type.GetType("UnityEngine.Rendering.Universal.Light2D, Unity.RenderPipelines.Universal.Runtime");
            if (type == null) return;
            var go = new GameObject("Global Light 2D");
            var light = go.AddComponent(type);
            var so = new SerializedObject(light);
            var lightType = so.FindProperty("m_LightType");
            if (lightType != null) lightType.intValue = 4;
            var intensity = so.FindProperty("m_Intensity");
            if (intensity != null) intensity.floatValue = 1f;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetZones(OverworldMap map, ContentRefs content)
        {
            var so = new SerializedObject(map);
            var zones = so.FindProperty("zones");
            zones.arraySize = WorldData.Zones.Length;
            for (int i = 0; i < WorldData.Zones.Length; i++)
            {
                var z = WorldData.Zones[i];
                var p = zones.GetArrayElementAtIndex(i);
                p.FindPropertyRelative("name").stringValue = z.Name;
                p.FindPropertyRelative("area").rectIntValue = new RectInt(z.X, z.Y, z.W, z.H);
                p.FindPropertyRelative("encounters").objectReferenceValue = content.Table(z.Table);
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // Bilan dans la Console : ce qui manque saute aux yeux
        private static void Report(Transform entities)
        {
            int roamers = 0, recruits = 0;
            foreach (var r in entities.GetComponentsInChildren<RoamingEnemy>(true))
            {
                roamers++;
                var sr = r.GetComponentInChildren<SpriteRenderer>(true);
                if (sr == null || sr.sprite == null) Debug.LogWarning($"[UniQuest] {r.name} : pas de sprite (Art/Enemies copié ?)");
            }
            foreach (var n in entities.GetComponentsInChildren<RecruitNPC>(true))
            {
                recruits++;
                var sr = n.GetComponentInChildren<SpriteRenderer>(true);
                if (sr == null || sr.sprite == null) Debug.LogWarning($"[UniQuest] {n.name} : pas de sprite (Art/Characters copié ?)");
                if (new SerializedObject(n).FindProperty("joins").objectReferenceValue == null)
                    Debug.LogWarning($"[UniQuest] {n.name} : fiche CharacterData introuvable");
            }
            Debug.Log($"[UniQuest] Overworld générée : {roamers} meute(s), {recruits} recrue(s).");
        }

        private static void BuildEntity(WorldEntity e, Transform parent, OverworldMap map, ContentRefs content)
        {
            var go = new GameObject(e.Id);
            go.transform.SetParent(parent, false);
            var spriteGo = new GameObject("Sprite", typeof(SpriteRenderer));
            spriteGo.transform.SetParent(go.transform, false);
            var sr = spriteGo.GetComponent<SpriteRenderer>();

            MapEntity entity = null;
            switch (e.Kind)
            {
                case "sign":
                {
                    var npc = go.AddComponent<NPC>();
                    npc.Configure(e.Id, "", e.Lines, e.After);
                    sr.sprite = LoadSprite(Art + "/PixelQuest/Tiles/Decorations/Sign_1.png");
                    entity = npc;
                    break;
                }
                case "npc":
                case "healer":
                case "recruit":
                case "merchant":
                {
                    NPC npc;
                    if (e.Kind == "healer") npc = go.AddComponent<HealerNPC>();
                    else if (e.Kind == "merchant")
                    {
                        var m = go.AddComponent<MerchantNPC>();
                        var stock = new List<ItemData>();
                        foreach (var id in e.Items) { var item = content.Item(id); if (item != null) stock.Add(item); }
                        m.SetStock(stock.ToArray(), e.Items);
                        npc = m;
                    }
                    else if (e.Kind == "recruit")
                    {
                        var r = go.AddComponent<RecruitNPC>();
                        var joins = content.Character(e.Joins);
                        if (joins == null) Debug.LogError($"[UniQuest] Fiche personnage « {e.Joins} » absente de GameDatabase (Resources/UniQuest).");
                        r.SetRecruit(joins, e.Accept, e.Refuse, e.Joins);
                        npc = r;
                    }
                    else npc = go.AddComponent<NPC>();
                    npc.Configure(e.Id, e.Name, e.Lines, e.After);
                    sr.sprite = LoadSprite($"{Art}/Characters/{e.Sprite}.png");
                    spriteGo.transform.localPosition = new Vector3(0, 0.3f, 0);
                    entity = npc;
                    break;
                }
                case "chest":
                {
                    var chest = go.AddComponent<Chest>();
                    var items = new List<ItemCost>();
                    int gold = 0;
                    foreach (var entry in e.Items)
                    {
                        var parts = entry.Split(':');
                        if (parts[0] == "or") gold += int.Parse(parts[1]);
                        else items.Add(new ItemCost { item = content.Item(parts[0]), quantity = int.Parse(parts[1]) });
                    }
                    var closed = LoadSprite(Art + "/Tiles/ChestClosed.png");
                    ItemData key = null;
                    if (!string.IsNullOrEmpty(e.Key))
                    {
                        key = content.Item(e.Key);
                    }
                    chest.Configure(e.Id, gold, items.ToArray(), key, closed, LoadSprite(Art + "/Tiles/ChestOpen.png"));
                    sr.sprite = closed;
                    entity = chest;
                    break;
                }
                case "roamer":
                {
                    // Meute visible qui erre : "larve,larve_acide"
                    var roamer = go.AddComponent<RoamingEnemy>();
                    go.tag = UniQuest.Gameplay.CombatTrigger.EnemyTag;
                    var pack = new List<EnemyData>();
                    var ids = new List<string>();
                    foreach (var id in e.Enemy.Split(','))
                    {
                        ids.Add(id.Trim());
                        var d = content.Enemy(id.Trim());
                        if (d != null) pack.Add(d);
                        else Debug.LogError($"[UniQuest] Fiche ennemi « {id.Trim()} » absente de GameDatabase (Resources/UniQuest).");
                    }
                    roamer.ConfigureGroup(e.Id, pack.ToArray(), ids.ToArray());
                    EnemyData first = null;
                    if (pack.Count > 0)
                    {
                        first = pack[0];
                    }
                    if (first != null)
                    {
                        if (first.mapSprite != null)
                        {
                            sr.sprite = first.mapSprite;
                        }
                        else
                        {
                            sr.sprite = first.battleSprite;
                        }
                    }
                    else
                    {
                        sr.sprite = null;
                    }
                    spriteGo.transform.localPosition = new Vector3(0, 0.3f, 0);
                    // Une meute est dessinée un peu plus grande
                    float scale = 0.6f;
                    if (pack.Count > 1)
                    {
                        scale = 0.7f;
                    }
                    spriteGo.transform.localScale = Vector3.one * scale;
                    entity = roamer;
                    break;
                }
                case "boss":
                {
                    var boss = go.AddComponent<MapEnemy>();
                    go.tag = UniQuest.Gameplay.CombatTrigger.EnemyTag;
                    var data = content.Enemy(e.Enemy);
                    boss.Configure(e.Id, data, e.Name, e.Lines, e.Victory, e.Id == WorldData.FinalBossId, e.Enemy, e.Escort, e.AppearsAfter);
                    if (data != null)
                    {
                        if (data.mapSprite != null)
                        {
                            sr.sprite = data.mapSprite;
                        }
                        else
                        {
                            sr.sprite = data.battleSprite;
                        }
                    }
                    else
                    {
                        sr.sprite = null;
                    }
                    spriteGo.transform.localPosition = new Vector3(0, 0.5f, 0);
                    // Le boss final est dessiné en 128 px : un peu réduit sur la carte
                    if (e.Id == WorldData.FinalBossId)
                    {
                        spriteGo.transform.localScale = Vector3.one * 0.75f;
                    }
                    entity = boss;
                    break;
                }
            }

            if (entity == null) { Object.DestroyImmediate(go); return; }
            var cell = new Vector2Int(e.X, e.Y);
            entity.SetCell(cell);
            Set(entity, "spriteRenderer", sr);
            sr.sortingOrder = OverworldMap.SortingOrderFor(cell);
            go.transform.position = map.CellToWorld(cell);
            EditorUtility.SetDirty(entity);
        }

        private static OverworldHUD OverworldHUD(Transform canvas)
        {
            var root = UIKit.Rect("HUD", canvas);
            UIKit.Fill(root);
            var group = root.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;

            var zoneBox = UIKit.PanelBox(root, "Zone");
            zoneBox.raycastTarget = false;
            UIKit.Place(zoneBox.rectTransform, 0f, 1f, 0f, 1f, 12, -12, 240, 34);
            var zoneText = UIKit.Text(zoneBox.transform, "ZoneName", "Village", 17, TextAlignmentOptions.MidlineLeft, Theme.accent);
            UIKit.Fill(zoneText.rectTransform, 14, 0, 10, 0);

            var leader = UIPrefabs.HUD(root, "Leader", false, false, true, 240);
            UIKit.Place((RectTransform)leader.transform, 0f, 1f, 0f, 1f, 12, -50, 240, 58);

            var menuHint = UIKit.PanelBox(root, "MenuHint");
            menuHint.raycastTarget = false;
            UIKit.Place(menuHint.rectTransform, 1f, 1f, 1f, 1f, -12, -12, 150, 30);
            var mh = UIKit.Text(menuHint.transform, "Text", "Échap : Menu", 15, TextAlignmentOptions.Center);
            UIKit.Fill(mh.rectTransform);

            var banner = UIKit.PanelBox(canvas, "ZoneBanner");
            banner.raycastTarget = false;
            UIKit.Place(banner.rectTransform, 0.5f, 1f, 0.5f, 1f, 0, -64, 380, 48);
            var bannerGroup = banner.gameObject.AddComponent<CanvasGroup>();
            bannerGroup.alpha = 0f;
            bannerGroup.blocksRaycasts = false;
            var bannerText = UIKit.Text(banner.transform, "Text", "", 24, TextAlignmentOptions.Center, Theme.text);
            UIKit.Fill(bannerText.rectTransform);

            var hud = root.gameObject.AddComponent<OverworldHUD>();
            Set(hud, "hudGroup", group);
            Set(hud, "zoneText", zoneText);
            Set(hud, "leaderHUD", leader);
            Set(hud, "zoneBanner", bannerGroup);
            Set(hud, "zoneBannerText", bannerText);
            return hud;
        }

        private static DialogueBox DialogueBox(Transform canvas)
        {
            var box = UIKit.PanelBox(canvas, "DialogueBox");
            UIKit.Place(box.rectTransform, 0.5f, 0f, 0.5f, 0f, 0, 12, 900, 126);
            var speakerFrame = UIKit.PanelBox(box.transform, "Speaker");
            UIKit.Place(speakerFrame.rectTransform, 0f, 1f, 0f, 0f, 18, -8, 220, 34);
            var speaker = UIKit.Text(speakerFrame.transform, "Name", "", 17, TextAlignmentOptions.Center, Theme.accent);
            UIKit.Fill(speaker.rectTransform);
            var line = UIKit.Text(box.transform, "Line", "", 20, TextAlignmentOptions.TopLeft);
            UIKit.Fill(line.rectTransform, 24, 18, 44, 30);
            var typewriter = line.gameObject.AddComponent<TypewriterText>();
            var arrow = ContinueArrow(box.transform);

            var d = box.gameObject.AddComponent<DialogueBox>();
            Set(d, "speakerText", speaker);
            Set(d, "speakerFrame", speakerFrame.gameObject);
            Set(d, "lineText", typewriter);
            Set(d, "continueIndicator", arrow);
            box.gameObject.SetActive(false);
            return d;
        }

        private static PauseMenu PauseMenu(Transform canvas, PartySelectPanel partySelect, ConfirmPopup confirm, NotificationToast toast)
        {
            var root = UIKit.Rect("PauseMenu", canvas);
            UIKit.Fill(root);
            var dim = UIKit.Image(root, "Dim", UIKit.White, new Color(0f, 0f, 0f, 0.6f), raycast: true);
            UIKit.Fill(dim.rectTransform);

            var tabs = UIKit.PanelBox(root, "Tabs");
            UIKit.Place(tabs.rectTransform, 0.5f, 1f, 0.5f, 1f, 0, -10, 936, 46);
            var tabRow = UIKit.Rect("Row", tabs.transform);
            UIKit.Fill(tabRow, 30, 8, 16, 8);
            UIKit.HorizontalList(tabRow, 20);
            var tTeam = UIKit.MenuButton(tabRow, "Team", "Équipe", 30, 19, TextAlignmentOptions.Center, 0);
            var tInv = UIKit.MenuButton(tabRow, "Inventory", "Inventaire", 30, 19, TextAlignmentOptions.Center, 0);
            var tSave = UIKit.MenuButton(tabRow, "Save", "Sauvegarde", 30, 19, TextAlignmentOptions.Center, 0);
            var tQuit = UIKit.MenuButton(tabRow, "Quit", "Quitter", 30, 19, TextAlignmentOptions.Center, 0);

            var content = UIKit.Rect("Content", root);
            UIKit.Place(content, 0.5f, 0f, 0.5f, 0f, 0, 12, 936, 462);

            var team = TeamMenu(content);
            var inventory = InventoryMenu(content, partySelect, confirm, toast);
            var save = UIPrefabs.SaveMenu(content, confirm, toast);
            UIKit.Fill((RectTransform)save.transform);

            var menu = root.gameObject.AddComponent<PauseMenu>();
            Set(menu, "teamTab", tTeam);
            Set(menu, "inventoryTab", tInv);
            Set(menu, "saveTab", tSave);
            Set(menu, "quitTab", tQuit);
            Set(menu, "teamMenu", team);
            Set(menu, "inventoryMenu", inventory);
            Set(menu, "saveMenu", save);
            Set(menu, "confirmPopup", confirm);
            Set(menu, "mainMenuScene", SceneNames.MainMenu);
            root.gameObject.SetActive(false);
            return menu;
        }

        private static TeamMenu TeamMenu(Transform content)
        {
            var box = UIKit.PanelBox(content, "TeamMenu");
            UIKit.Fill(box.rectTransform);

            var list = UIKit.Rect("Members", box.transform);
            UIKit.Place(list, 0f, 1f, 0f, 1f, 32, -18, 290, 420);
            UIKit.VerticalList(list, 6);

            var hud = UIPrefabs.HUD(box.transform, "Detail", true, true, true, 330);
            UIKit.Place((RectTransform)hud.transform, 0f, 1f, 0f, 1f, 340, -18, 330, 94);
            var portrait = UIKit.Image(box.transform, "Portrait", null, Color.white);
            UIKit.Place(portrait.rectTransform, 1f, 1f, 1f, 1f, -40, -10, 160, 160);
            portrait.preserveAspect = true;
            Set(hud, "spriteImage", portrait);
            Set(hud, "usePortrait", true);

            var atk = Stat(box.transform, "Attaque", 352, -124, 100, 60, 15);
            var def = Stat(box.transform, "Défense", 352, -146, 100, 60, 15);
            var spd = Stat(box.transform, "Vitesse", 540, -124, 100, 60, 15);
            var acc = Stat(box.transform, "Précision", 540, -146, 100, 60, 15);

            var atkTitle = UIKit.Text(box.transform, "AttacksTitle", "Attaques", 15, TextAlignmentOptions.MidlineLeft, Theme.accent);
            UIKit.Place(atkTitle.rectTransform, 0f, 1f, 0f, 1f, 352, -180, 300, 20);
            var attacks = UIKit.Rect("Attacks", box.transform);
            UIKit.Place(attacks, 0f, 1f, 0f, 1f, 352, -202, 540, 110);
            UIKit.VerticalList(attacks, 1);

            var weapon = UIKit.Rect("Weapon", box.transform);
            UIKit.Place(weapon, 0f, 0f, 0f, 0f, 352, 30, 540, 90);
            var wTitle = UIKit.Text(weapon, "Title", "Arme", 15, TextAlignmentOptions.MidlineLeft, Theme.accent);
            UIKit.Place(wTitle.rectTransform, 0f, 1f, 0f, 1f, 0, 0, 200, 20);
            var wIcon = UIKit.Image(weapon, "Icon", null, Color.white);
            UIKit.Place(wIcon.rectTransform, 0f, 1f, 0f, 1f, 0, -26, 48, 48);
            var wName = UIKit.Text(weapon, "Name", "", 18, TextAlignmentOptions.MidlineLeft);
            UIKit.Place(wName.rectTransform, 0f, 1f, 0f, 1f, 60, -26, 400, 24);
            var wBonus = UIKit.Text(weapon, "Bonus", "", 15, TextAlignmentOptions.MidlineLeft, Theme.textMuted);
            UIKit.Place(wBonus.rectTransform, 0f, 1f, 0f, 1f, 60, -50, 400, 20);
            var wHint = UIKit.Text(weapon, "Hint", "Améliorable avec les matériaux des larves (Inventaire).", 12,
                                   TextAlignmentOptions.MidlineLeft, Theme.textMuted);
            UIKit.Place(wHint.rectTransform, 0f, 1f, 0f, 1f, 60, -70, 460, 18);

            var menu = box.gameObject.AddComponent<TeamMenu>();
            Set(menu, "listContainer", list);
            Set(menu, "memberPrefab", UIPrefabs.MemberRow);
            Set(menu, "detailHUD", hud);
            Set(menu, "attackValue", atk);
            Set(menu, "defenseValue", def);
            Set(menu, "speedValue", spd);
            Set(menu, "accuracyValue", acc);
            Set(menu, "attacksContainer", attacks);
            Set(menu, "attackRowPrefab", UIPrefabs.AttackRowText);
            Set(menu, "weaponGroup", weapon.gameObject);
            Set(menu, "weaponIcon", wIcon);
            Set(menu, "weaponName", wName);
            Set(menu, "weaponBonus", wBonus);
            box.gameObject.SetActive(false);
            return menu;
        }

        // La boutique du marchand
        private static ShopMenu ShopMenu(Transform canvas, NotificationToast toast)
        {
            var box = UIKit.PanelBox(canvas, "ShopMenu");
            UIKit.Place(box.rectTransform, 0.5f, 0.5f, 0.5f, 0.5f, 0, 10, 760, 380);
            var title = UIKit.Text(box.transform, "Title", "Marchand", 20, TextAlignmentOptions.MidlineLeft, Theme.accent);
            UIKit.Place(title.rectTransform, 0f, 1f, 0f, 1f, 28, -14, 400, 28);
            var gold = UIKit.Text(box.transform, "Gold", "Or : 0", 18, TextAlignmentOptions.MidlineRight, Theme.accent);
            UIKit.Place(gold.rectTransform, 1f, 1f, 1f, 1f, -28, -14, 200, 28);

            var mode = UIKit.Text(box.transform, "Mode", "ACHETER", 16, TextAlignmentOptions.MidlineLeft, Theme.textMuted);
            UIKit.Place(mode.rectTransform, 0f, 1f, 0f, 1f, 28, -44, 400, 22);

            var list = UIKit.Rect("List", box.transform);
            UIKit.Place(list, 0f, 1f, 0f, 1f, 28, -70, 400, 266);
            var empty = UIKit.Text(box.transform, "Empty", "", 16, TextAlignmentOptions.Center, Theme.textMuted);
            UIKit.Place(empty.rectTransform, 0f, 1f, 0f, 1f, 28, -150, 400, 30);
            UIKit.VerticalList(list, 2);

            var detail = UIKit.Rect("Detail", box.transform);
            UIKit.Place(detail, 1f, 1f, 1f, 1f, -28, -56, 280, 280);
            var icon = UIKit.Image(detail, "Icon", null, Color.white);
            UIKit.Place(icon.rectTransform, 0f, 1f, 0f, 1f, 0, 0, 56, 56);
            var name = UIKit.Text(detail, "Name", "", 18, TextAlignmentOptions.MidlineLeft, Theme.accent);
            UIKit.Place(name.rectTransform, 0f, 1f, 0f, 1f, 66, -14, 214, 26);
            var desc = UIKit.Text(detail, "Description", "", 15, TextAlignmentOptions.TopLeft);
            UIKit.Place(desc.rectTransform, 0f, 1f, 0f, 1f, 0, -70, 280, 130);
            var owned = UIKit.Text(detail, "Owned", "", 14, TextAlignmentOptions.MidlineLeft, Theme.textMuted);
            UIKit.Place(owned.rectTransform, 0f, 1f, 0f, 1f, 0, -206, 280, 22);

            var hint = UIKit.Text(box.transform, "Hint", "Entrée : valider · Q / E : acheter ou vendre · Échap : quitter", 12, TextAlignmentOptions.MidlineLeft, Theme.textMuted);
            UIKit.Place(hint.rectTransform, 0f, 0f, 0f, 0f, 28, 10, 700, 20);

            var menu = box.gameObject.AddComponent<ShopMenu>();
            Set(menu, "titleText", title);
            Set(menu, "goldText", gold);
            Set(menu, "modeText", mode);
            Set(menu, "emptyText", empty);
            Set(menu, "listContainer", list);
            Set(menu, "rowPrefab", UIPrefabs.ItemRow);
            Set(menu, "detailIcon", icon);
            Set(menu, "detailName", name);
            Set(menu, "detailDescription", desc);
            Set(menu, "detailOwned", owned);
            Set(menu, "toast", toast);
            box.gameObject.SetActive(false);
            return menu;
        }

        private static InventoryMenu InventoryMenu(Transform content, PartySelectPanel partySelect, ConfirmPopup confirm, NotificationToast toast)
        {
            var box = UIKit.PanelBox(content, "InventoryMenu");
            UIKit.Fill(box.rectTransform);

            string[] names = { "Tout", "Soins", "Boosts", "Matériaux", "Clés", "Snacks" };
            var labels = new Object[names.Length];
            var underlines = new Object[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                var t = UIKit.Text(box.transform, "Cat" + i, names[i], 16, TextAlignmentOptions.Center);
                UIKit.Place(t.rectTransform, 0f, 1f, 0f, 1f, 28 + i * 88, -14, 84, 24);
                var u = UIKit.Image(box.transform, "Underline" + i, UIKit.White, Theme.accent);
                UIKit.Place(u.rectTransform, 0f, 1f, 0f, 1f, 40 + i * 88, -38, 60, 2);
                labels[i] = t;
                underlines[i] = u.gameObject;
            }
            var catHint = UIKit.Text(box.transform, "CatHint", "Q / E : catégorie", 12, TextAlignmentOptions.MidlineLeft, Theme.textMuted);
            UIKit.Place(catHint.rectTransform, 0f, 1f, 0f, 1f, 560, -14, 150, 24);
            var goldText = UIKit.Text(box.transform, "Gold", "Or : 0", 16, TextAlignmentOptions.MidlineRight, Theme.accent);
            UIKit.Place(goldText.rectTransform, 1f, 1f, 1f, 1f, -24, -14, 160, 24);

            var grid = UIKit.Rect("Grid", box.transform);
            UIKit.Place(grid, 0f, 1f, 0f, 1f, 28, -54, 540, 390);
            var gl = grid.gameObject.AddComponent<GridLayoutGroup>();
            gl.cellSize = new Vector2(98, 78);
            gl.spacing = new Vector2(8, 8);
            gl.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gl.constraintCount = 5;
            var empty = UIKit.Text(box.transform, "Empty", "Rien dans cette catégorie.", 16, TextAlignmentOptions.Center, Theme.textMuted);
            UIKit.Place(empty.rectTransform, 0f, 1f, 0f, 1f, 28, -120, 540, 30);

            var detail = UIKit.Rect("Detail", box.transform);
            UIKit.Place(detail, 1f, 1f, 1f, 1f, -24, -54, 320, 390);
            var dIcon = UIKit.Image(detail, "Icon", null, Color.white);
            UIKit.Place(dIcon.rectTransform, 0f, 1f, 0f, 1f, 0, 0, 64, 64);
            var dName = UIKit.Text(detail, "Name", "", 20, TextAlignmentOptions.MidlineLeft, Theme.accent);
            UIKit.Place(dName.rectTransform, 0f, 1f, 0f, 1f, 76, -6, 244, 26);
            var dCat = UIKit.Text(detail, "Category", "", 14, TextAlignmentOptions.MidlineLeft, Theme.textMuted);
            UIKit.Place(dCat.rectTransform, 0f, 1f, 0f, 1f, 76, -34, 244, 20);
            var dDesc = UIKit.Text(detail, "Description", "", 16, TextAlignmentOptions.TopLeft);
            UIKit.Place(dDesc.rectTransform, 0f, 1f, 0f, 1f, 0, -78, 320, 150);
            var useHint = UIKit.Text(detail, "UseHint", "Entrée : utiliser / jeter", 12, TextAlignmentOptions.MidlineLeft, Theme.textMuted);
            UIKit.Place(useHint.rectTransform, 0f, 0f, 0f, 0f, 0, 110, 320, 18);

            var actions = UIKit.PanelBox(box.transform, "Actions");
            UIKit.Place(actions.rectTransform, 1f, 0f, 1f, 0f, -24, 20, 260, 90);
            var aList = UIKit.Rect("List", actions.transform);
            UIKit.Fill(aList, 32, 12, 12, 12);
            UIKit.VerticalList(aList, 2);
            var primary = UIKit.MenuButton(aList, "Primary", "Utiliser", 30, 18);
            var discard = UIKit.MenuButton(aList, "Discard", "Jeter", 30, 18);
            actions.gameObject.AddComponent<MenuPanel>();
            actions.gameObject.SetActive(false);

            var menu = box.gameObject.AddComponent<InventoryMenu>();
            Set(menu, "goldText", goldText);
            Set(menu, "theme", Theme);
            Set(menu, "categoryLabels", labels);
            Set(menu, "categoryUnderlines", underlines);
            Set(menu, "gridContainer", grid);
            Set(menu, "slotPrefab", UIPrefabs.InventorySlot);
            Set(menu, "columns", 5);
            Set(menu, "emptyMessage", empty.gameObject);
            Set(menu, "detailGroup", detail.gameObject);
            Set(menu, "detailIcon", dIcon);
            Set(menu, "detailName", dName);
            Set(menu, "detailCategory", dCat);
            Set(menu, "detailDescription", dDesc);
            Set(menu, "actionsPanel", actions.GetComponent<MenuPanel>());
            Set(menu, "primaryButton", primary);
            Set(menu, "primaryLabel", UIKit.LabelOf(primary));
            Set(menu, "discardButton", discard);
            Set(menu, "partySelect", partySelect);
            Set(menu, "confirmPopup", confirm);
            Set(menu, "toast", toast);
            box.gameObject.SetActive(false);
            return menu;
        }
    }
}
