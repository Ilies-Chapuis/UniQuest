using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UniQuest.UI;
using static UniQuest.EditorTools.BuilderUtil;

namespace UniQuest.EditorTools
{
    // Prefabs et panneaux partagés
    public static class UIPrefabs
    {
        public static PartyMemberButton MemberRow;
        public static AttackButton AttackButtonRow;
        public static AttackRow AttackRowText;
        public static ItemRowButton ItemRow;
        public static ItemRowButton InventorySlot;
        public static SaveSlotButton SaveSlot;

        private static string Dir
        {
            get { return PrefabDir + "/UI"; }
        }

        public static void BuildAll()
        {
            EnsureFolder(Dir);
            MemberRow = Save(BuildMemberRow(), "MemberRow").GetComponent<PartyMemberButton>();
            AttackButtonRow = Save(BuildAttackButton(), "AttackButton").GetComponent<AttackButton>();
            AttackRowText = Save(BuildAttackRowText(), "AttackRow").GetComponent<AttackRow>();
            ItemRow = Save(BuildItemRow(), "ItemRow").GetComponent<ItemRowButton>();
            InventorySlot = Save(BuildInventorySlot(), "InventorySlot").GetComponent<ItemRowButton>();
            SaveSlot = Save(BuildSaveSlot(), "SaveSlot").GetComponent<SaveSlotButton>();
        }

        private static GameObject Save(GameObject temp, string name)
        {
            var asset = PrefabUtility.SaveAsPrefabAsset(temp, $"{Dir}/{name}.prefab");
            Object.DestroyImmediate(temp);
            return asset;
        }

        private static Transform TempRoot()
        {
            return new GameObject("_temp", typeof(RectTransform)).transform;
        }

        private static GameObject Detach(Component c)
        {
            var go = c.gameObject;
            var root = go.transform.parent;
            go.transform.SetParent(null, false);
            Object.DestroyImmediate(root.gameObject);
            return go;
        }

        private static GameObject BuildMemberRow()
        {
            var b = UIKit.MenuButton(TempRoot(), "MemberRow", "Nom", 44, 17);
            var label = UIKit.LabelOf(b);
            UIKit.Place(label.rectTransform, 0f, 1f, 0f, 1f, 44, -2, 150, 22);

            var icon = UIKit.Image(b.transform, "Icon", null, Color.white);
            UIKit.Place(icon.rectTransform, 0f, 0.5f, 0f, 0.5f, 6, 0, 34, 34);
            icon.preserveAspect = true;

            var info = UIKit.Text(b.transform, "Info", "Niv. 1", 13, TextAlignmentOptions.MidlineLeft, UIKit.Theme.textMuted);
            UIKit.Place(info.rectTransform, 0f, 0f, 0f, 0f, 44, 2, 150, 18);

            var bar = UIKit.Bar(b.transform, "HP", StatBar.BarKind.Health, false);
            UIKit.Place(bar.GetComponent<RectTransform>(), 1f, 0.5f, 1f, 0.5f, -10, -6, 90, 10);

            var marker = UIKit.Text(b.transform, "Active", "AU COMBAT", 11, TextAlignmentOptions.MidlineRight, UIKit.Theme.accent);
            UIKit.Place(marker.rectTransform, 1f, 1f, 1f, 1f, -10, -2, 100, 16);

            var c = b.gameObject.AddComponent<PartyMemberButton>();
            Set(c, "nameText", label);
            Set(c, "infoText", info);
            Set(c, "hpBar", bar);
            Set(c, "icon", icon);
            Set(c, "activeMarker", marker.gameObject);
            return Detach(c);
        }

        private static GameObject BuildAttackButton()
        {
            var b = UIKit.MenuButton(TempRoot(), "AttackButton", "Attaque", 28, 17);
            var info = UIKit.Text(b.transform, "Info", "Fer", 13, TextAlignmentOptions.MidlineRight, UIKit.Theme.textMuted);
            UIKit.Fill(info.rectTransform, 0, 0, 10, 0);
            var c = b.gameObject.AddComponent<AttackButton>();
            Set(c, "nameText", UIKit.LabelOf(b));
            Set(c, "infoText", info);
            Set(b.GetComponent<UniQuest.UI.MenuButton>(), "labels", new Object[] { UIKit.LabelOf(b), info });
            return Detach(c);
        }

        private static GameObject BuildAttackRowText()
        {
            var rt = UIKit.Rect("AttackRow", TempRoot());
            rt.gameObject.AddComponent<LayoutElement>().preferredHeight = 20;
            var name = UIKit.Text(rt, "Name", "Attaque", 14);
            UIKit.Fill(name.rectTransform, 4, 0, 0, 0);
            var info = UIKit.Text(rt, "Info", "Fer · 40", 13, TextAlignmentOptions.MidlineRight, UIKit.Theme.textMuted);
            UIKit.Fill(info.rectTransform, 0, 0, 4, 0);
            var c = rt.gameObject.AddComponent<AttackRow>();
            Set(c, "nameText", name);
            Set(c, "infoText", info);
            Set(c, "theme", UIKit.Theme);
            return Detach(c);
        }

        private static GameObject BuildItemRow()
        {
            var b = UIKit.MenuButton(TempRoot(), "ItemRow", "Objet", 28, 17, labelPadding: 34);
            var icon = UIKit.Image(b.transform, "Icon", null, Color.white);
            UIKit.Place(icon.rectTransform, 0f, 0.5f, 0f, 0.5f, 8, 0, 20, 20);
            icon.preserveAspect = true;
            var qty = UIKit.Text(b.transform, "Quantity", "×1", 14, TextAlignmentOptions.MidlineRight, UIKit.Theme.textMuted);
            UIKit.Fill(qty.rectTransform, 0, 0, 10, 0);
            var c = b.gameObject.AddComponent<ItemRowButton>();
            Set(c, "icon", icon);
            Set(c, "nameText", UIKit.LabelOf(b));
            Set(c, "quantityText", qty);
            return Detach(c);
        }

        private static GameObject BuildInventorySlot()
        {
            var rt = UIKit.Rect("InventorySlot", TempRoot());
            var bg = rt.gameObject.AddComponent<Image>();
            bg.sprite = UIKit.BarBack;
            bg.type = UnityEngine.UI.Image.Type.Sliced;
            var button = rt.gameObject.AddComponent<Button>();
            button.targetGraphic = bg;
            button.transition = Selectable.Transition.None;

            var outline = UIKit.Image(rt, "Selected", UIKit.Highlight, Color.white, sliced: true);
            UIKit.Fill(outline.rectTransform);
            outline.enabled = false;

            var icon = UIKit.Image(rt, "Icon", null, Color.white);
            UIKit.Place(icon.rectTransform, 0.5f, 0.5f, 0.5f, 0.5f, 0, 6, 32, 32);
            icon.preserveAspect = true;
            var name = UIKit.Text(rt, "Name", "Objet", 11, TextAlignmentOptions.Bottom);
            UIKit.Fill(name.rectTransform, 2, 3, 2, 0);
            var qty = UIKit.Text(rt, "Quantity", "×1", 12, TextAlignmentOptions.TopRight, UIKit.Theme.textMuted);
            UIKit.Fill(qty.rectTransform, 0, 0, 5, 3);

            var mb = rt.gameObject.AddComponent<UniQuest.UI.MenuButton>();
            Set(mb, "theme", UIKit.Theme);
            Set(mb, "labels", new Object[] { name });
            Set(mb, "selectedBackground", outline);
            rt.gameObject.AddComponent<NoCursor>();

            var c = rt.gameObject.AddComponent<ItemRowButton>();
            Set(c, "icon", icon);
            Set(c, "nameText", name);
            Set(c, "quantityText", qty);
            return Detach(c);
        }

        private static GameObject BuildSaveSlot()
        {
            var b = UIKit.MenuButton(TempRoot(), "SaveSlot", "Emplacement", 66, 18);
            var title = UIKit.LabelOf(b);
            UIKit.Place(title.rectTransform, 0f, 1f, 0f, 1f, 14, -6, 420, 24);
            var party = UIKit.Text(b.transform, "Party", "", 14, TextAlignmentOptions.MidlineLeft, UIKit.Theme.textMuted);
            UIKit.Place(party.rectTransform, 0f, 0f, 0f, 0f, 14, 8, 440, 22);
            var date = UIKit.Text(b.transform, "Date", "", 13, TextAlignmentOptions.MidlineRight, UIKit.Theme.textMuted);
            UIKit.Place(date.rectTransform, 1f, 1f, 1f, 1f, -12, -6, 220, 22);
            var details = UIKit.Text(b.transform, "Details", "", 13, TextAlignmentOptions.MidlineRight, UIKit.Theme.textMuted);
            UIKit.Place(details.rectTransform, 1f, 0f, 1f, 0f, -12, 8, 260, 22);
            var c = b.gameObject.AddComponent<SaveSlotButton>();
            Set(c, "titleText", title);
            Set(c, "partyText", party);
            Set(c, "dateText", date);
            Set(c, "detailsText", details);
            return Detach(c);
        }

        public static ConfirmPopup Confirm(Transform canvas)
        {
            var box = UIKit.PanelBox(canvas, "ConfirmPopup");
            UIKit.Place(box.rectTransform, 0.5f, 0.5f, 0.5f, 0.5f, 0, 0, 440, 140);
            var msg = UIKit.Text(box.transform, "Message", "Êtes-vous sûr ?", 17, TextAlignmentOptions.Center);
            UIKit.Place(msg.rectTransform, 0.5f, 1f, 0.5f, 1f, 0, -14, 400, 64);

            var row = UIKit.Rect("Buttons", box.transform);
            UIKit.Place(row, 0.5f, 0f, 0.5f, 0f, 0, 16, 300, 30);
            UIKit.HorizontalList(row, 24);
            var yes = UIKit.MenuButton(row, "Yes", "Oui", 30, 18, TextAlignmentOptions.Center, 0);
            var no = UIKit.MenuButton(row, "No", "Non", 30, 18, TextAlignmentOptions.Center, 0);

            var c = box.gameObject.AddComponent<ConfirmPopup>();
            Set(c, "messageText", msg);
            Set(c, "yesButton", yes);
            Set(c, "noButton", no);
            Set(c, "yesLabel", UIKit.LabelOf(yes));
            Set(c, "noLabel", UIKit.LabelOf(no));
            box.gameObject.SetActive(false);
            return c;
        }

        public static NotificationToast Toast(Transform canvas)
        {
            var box = UIKit.PanelBox(canvas, "Toast");
            box.raycastTarget = false;
            UIKit.Place(box.rectTransform, 0.5f, 1f, 0.5f, 1f, 0, -12, 440, 40);
            var icon = UIKit.Image(box.transform, "Icon", null, Color.white);
            UIKit.Place(icon.rectTransform, 0f, 0.5f, 0f, 0.5f, 12, 0, 24, 24);
            icon.preserveAspect = true;
            var msg = UIKit.Text(box.transform, "Message", "", 16, TextAlignmentOptions.Center);
            UIKit.Fill(msg.rectTransform, 40, 0, 16, 0);
            var c = box.gameObject.AddComponent<NotificationToast>();
            Set(c, "messageText", msg);
            Set(c, "icon", icon);
            box.GetComponent<CanvasGroup>().alpha = 0f;
            return c;
        }

        public static PartySelectPanel PartySelect(Transform canvas)
        {
            var box = UIKit.PanelBox(canvas, "PartySelect");
            UIKit.Place(box.rectTransform, 0.5f, 0.5f, 0.5f, 0.5f, 0, 10, 420, 390);
            var title = UIKit.Text(box.transform, "Title", "Qui ?", 18, TextAlignmentOptions.Center, UIKit.Theme.accent);
            UIKit.Place(title.rectTransform, 0.5f, 1f, 0.5f, 1f, 0, -12, 390, 28);
            var list = UIKit.Rect("List", box.transform);
            UIKit.Fill(list, 30, 40, 16, 46);
            UIKit.VerticalList(list, 4);
            var hint = UIKit.Text(box.transform, "Hint", "", 13, TextAlignmentOptions.Center, UIKit.Theme.textMuted);
            UIKit.Place(hint.rectTransform, 0.5f, 0f, 0.5f, 0f, 0, 10, 390, 24);

            var c = box.gameObject.AddComponent<PartySelectPanel>();
            Set(c, "titleText", title);
            Set(c, "hintText", hint);
            Set(c, "listContainer", list);
            Set(c, "memberPrefab", MemberRow);
            box.gameObject.SetActive(false);
            return c;
        }

        // Le menu de sauvegarde / chargement
        public static SaveMenu SaveMenu(Transform parent, ConfirmPopup confirm, NotificationToast toast)
        {
            var box = UIKit.PanelBox(parent, "SaveMenu");
            var saveLabel = UIKit.Text(box.transform, "SaveMode", "Sauvegarder", 18, TextAlignmentOptions.MidlineLeft);
            UIKit.Place(saveLabel.rectTransform, 0f, 1f, 0f, 1f, 30, -14, 150, 26);
            var loadLabel = UIKit.Text(box.transform, "LoadMode", "Charger", 18, TextAlignmentOptions.MidlineLeft);
            UIKit.Place(loadLabel.rectTransform, 0f, 1f, 0f, 1f, 190, -14, 150, 26);
            var hint = UIKit.Text(box.transform, "ModeHint", "Q / E : changer de mode", 13, TextAlignmentOptions.MidlineRight, UIKit.Theme.textMuted);
            UIKit.Place(hint.rectTransform, 1f, 1f, 1f, 1f, -20, -14, 260, 26);

            var list = UIKit.Rect("Slots", box.transform);
            UIKit.Fill(list, 30, 16, 20, 52);
            UIKit.VerticalList(list, 8);

            var c = box.gameObject.AddComponent<SaveMenu>();
            Set(c, "theme", UIKit.Theme);
            Set(c, "saveModeLabel", saveLabel);
            Set(c, "loadModeLabel", loadLabel);
            Set(c, "modeHint", hint.gameObject);
            Set(c, "slotContainer", list);
            Set(c, "slotPrefab", SaveSlot);
            Set(c, "confirmPopup", confirm);
            Set(c, "toast", toast);
            box.gameObject.SetActive(false);
            return c;
        }

        // Fiche de personnage
        public static CharacterHUD HUD(Transform parent, string name, bool withMana, bool withXP, bool withValues, float width)
        {
            float height = 58;
            if (withMana)
            {
                height += 20;
            }
            if (withXP)
            {
                height += 16;
            }
            var box = UIKit.PanelBox(parent, name);
            box.raycastTarget = false;
            box.rectTransform.sizeDelta = new Vector2(width, height);

            var n = UIKit.Text(box.transform, "Name", "Nom", 18);
            UIKit.Place(n.rectTransform, 0f, 1f, 0f, 1f, 12, -8, width - 90, 22);
            var lvl = UIKit.Text(box.transform, "Level", "Niv. 1", 15, TextAlignmentOptions.MidlineRight);
            UIKit.Place(lvl.rectTransform, 1f, 1f, 1f, 1f, -12, -8, 70, 22);
            var type = UIKit.Text(box.transform, "Type", "Type", 12, TextAlignmentOptions.MidlineLeft, UIKit.Theme.textMuted);
            UIKit.Place(type.rectTransform, 0f, 1f, 0f, 1f, 12, -28, width - 24, 16);

            float y = -46;
            var hp = UIKit.BarRow(box.transform, "PV", StatBar.BarKind.Health, y, width - 24, 12, withValues);
            StatBar mp = null, xp = null;
            if (withMana) { y -= 20; mp = UIKit.BarRow(box.transform, "PM", StatBar.BarKind.Mana, y, width - 24, 12, withValues); }
            if (withXP) { y -= 18; xp = UIKit.BarRow(box.transform, "XP", StatBar.BarKind.Experience, y, width - 24, 6, false); }

            var hud = box.gameObject.AddComponent<CharacterHUD>();
            Set(hud, "nameText", n);
            Set(hud, "levelText", lvl);
            Set(hud, "typeText", type);
            Set(hud, "hpBar", hp);
            if (mp != null) Set(hud, "mpBar", mp);
            if (xp != null) Set(hud, "xpBar", xp);
            return hud;
        }
    }
}
