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
    // Les fiches de données du jeu
    public class ContentRefs
    {
        public GameDatabase Database;
        private readonly Dictionary<string, EncounterTable> tables = new Dictionary<string, EncounterTable>();

        public CharacterData Character(string id)
        {
            return Database.FindCharacter(id);
        }

        public EnemyData Enemy(string id)
        {
            return Database.FindEnemy(id);
        }

        public ItemData Item(string id)
        {
            return Database.FindItem(id);
        }

        public EncounterTable Table(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            EncounterTable t;
            if (!tables.TryGetValue(id, out t))
            {
                t = AssetDatabase.LoadAssetAtPath<EncounterTable>($"{DataDir}/Encounters/Encounters_{id}.asset");
                tables[id] = t;
            }
            return t;
        }

        private const string DbPath = ResourcesDir + "/GameDatabase.asset";

        public static ContentRefs CreateOrLoad()
        {
            var refs = new ContentRefs();
            refs.Database = AssetDatabase.LoadAssetAtPath<GameDatabase>(DbPath);
            if (refs.Database == null) refs.Database = CreateAssets();
            else if (refs.Database.contentVersion < ContentVersion || MissingContent(refs.Database)) UpgradeAssets(refs.Database);
            if (MissingContent(refs.Database))
            {
                Debug.LogWarning("[UniQuest] Fiches cassées (souvent des .meta perdus) : la base est recréée de zéro.");
                refs.Database = RebuildData();
            }
            AssignSprites(refs.Database);
            AssetDatabase.SaveAssets();
            return refs;
        }

        private const int ContentVersion = 3;

        private static readonly string[] Folders = { "Attacks", "Items", "Weapons", "Characters", "Enemies", "Encounters" };

        private static IEnumerable<KeyValuePair<string, UnityEngine.Object>> AllAssets(DefaultContent c)
        {
            foreach (var a in c.Attacks.Values) yield return Pair("Attacks", a);
            foreach (var i in c.Items.Values) yield return Pair("Items", i);
            foreach (var w in c.Weapons.Values) yield return Pair("Weapons", w);
            foreach (var ch in c.Characters.Values) yield return Pair("Characters", ch);
            foreach (var e in c.Enemies.Values) yield return Pair("Enemies", e);
            foreach (var t in c.Encounters.Values) yield return Pair("Encounters", t);
        }

        private static KeyValuePair<string, UnityEngine.Object> Pair(string folder, UnityEngine.Object o)
        {
            return new KeyValuePair<string, UnityEngine.Object>($"{DataDir}/{folder}/{o.name}.asset", o);
        }

        // Supprime les fiches et la base, puis recrée tout
        private static GameDatabase RebuildData()
        {
            foreach (var dir in Folders) AssetDatabase.DeleteAsset($"{DataDir}/{dir}");
            AssetDatabase.DeleteAsset(DbPath);
            AssetDatabase.Refresh();
            return CreateAssets();
        }

        [MenuItem("UniQuest/Réparer les fiches (recrée Data)", priority = 20)]
        public static void RepairData()
        {
            if (!EditorUtility.DisplayDialog("UniQuest", "Recréer toutes les fiches (personnages, ennemis, objets) ?\nLes réglages faits à la main dans Data seront perdus.", "Recréer", "Annuler")) return;
            RebuildData();
            AssetDatabase.SaveAssets();
            Debug.Log("[UniQuest] Fiches recréées. Lance maintenant UniQuest > 1. Générer le jeu.");
        }

        // Une fiche du contenu manque dans la base (ou y est cassée)
        private static bool MissingContent(GameDatabase db)
        {
            var c = DefaultContent.Build();
            foreach (var id in c.Characters.Keys) if (db.FindCharacter(id) == null) return true;
            foreach (var id in c.Enemies.Keys) if (db.FindEnemy(id) == null) return true;
            foreach (var id in c.Items.Keys) if (db.FindItem(id) == null) return true;
            return false;
        }

        // Ajoute le nouveau contenu
        private static void UpgradeAssets(GameDatabase db)
        {
            var c = DefaultContent.Build();
            foreach (var dir in Folders) EnsureFolder($"{DataDir}/{dir}");

            var onDisk = new Dictionary<UnityEngine.Object, UnityEngine.Object>();
            var created = new List<KeyValuePair<string, UnityEngine.Object>>();
            foreach (var pair in AllAssets(c))
            {
                var existing = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(pair.Key);
                if (existing != null) onDisk[pair.Value] = existing;
                else created.Add(pair);
            }

            foreach (var pair in created)
            {
                var so = new SerializedObject(pair.Value);
                var it = so.GetIterator();
                while (it.Next(true))
                {
                    if (it.propertyType != SerializedPropertyType.ObjectReference || it.objectReferenceValue == null) continue;
                    UnityEngine.Object replacement;
                    if (onDisk.TryGetValue(it.objectReferenceValue, out replacement)) it.objectReferenceValue = replacement;
                }
                so.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.CreateAsset(pair.Value, pair.Key);
            }

            db.characters = Merge(db.characters, c.Characters.Values, x => x.id, onDisk);
            db.enemies = Merge(db.enemies, c.Enemies.Values, x => x.id, onDisk);
            db.items = Merge(db.items, c.Items.Values, x => x.id, onDisk);

            if (db.contentVersion < 2)
            {
                foreach (var e in db.enemies)
                {
                    EnemyData fresh;
                    if (e != null && c.Enemies.TryGetValue(e.id, out fresh)) { e.goldReward = fresh.goldReward; EditorUtility.SetDirty(e); }
                }
                foreach (var i in db.items)
                {
                    ItemData fresh;
                    if (i != null && i.price == 0 && c.Items.TryGetValue(i.id, out fresh)) { i.price = fresh.price; EditorUtility.SetDirty(i); }
                }
            }

            if (db.contentVersion < 3)
            {
                foreach (var ch in db.characters)
                {
                    if (ch == null || (ch.id != "docteur_bec" && ch.id != "gaspard")) continue;
                    ch.battleSprite = null; ch.portrait = null; ch.mapSprite = null;
                    EditorUtility.SetDirty(ch);
                }
                foreach (var e in db.enemies)
                {
                    EnemyData fresh;
                    if (e == null || !e.id.StartsWith("larve") || !c.Enemies.TryGetValue(e.id, out fresh)) continue;
                    e.stats = fresh.stats;
                    EditorUtility.SetDirty(e);
                }
                foreach (var fresh in c.Encounters.Values)
                {
                    var table = AssetDatabase.LoadAssetAtPath<EncounterTable>($"{DataDir}/Encounters/{fresh.name}.asset");
                    if (table == null) continue;
                    table.minGroup = fresh.minGroup;
                    table.maxGroup = fresh.maxGroup;
                    table.elitesAlone = fresh.elitesAlone;
                    table.extraChance = fresh.extraChance;
                    EditorUtility.SetDirty(table);
                }
            }

            db.contentVersion = ContentVersion;
            EditorUtility.SetDirty(db);
            AssetDatabase.SaveAssets();
            Debug.Log($"[UniQuest] Contenu mis à jour (version {ContentVersion}) : {created.Count} nouvelle(s) fiche(s).");
        }

        private static T[] Merge<T>(T[] current, IEnumerable<T> fresh, Func<T, string> id, Dictionary<UnityEngine.Object, UnityEngine.Object> onDisk)
            where T : UnityEngine.Object
        {
            var list = new List<T>(current ?? new T[0]);
            foreach (var f in fresh)
            {
                bool known = list.Exists(x => x != null && id(x) == id(f));
                if (known) continue;
                UnityEngine.Object disk;
                // La fiche déjà sur le disque si elle existe, sinon la nouvelle
                if (onDisk.TryGetValue(f, out disk))
                {
                    list.Add((T)disk);
                }
                else
                {
                    list.Add(f);
                }
            }
            return list.ToArray();
        }

        private static GameDatabase CreateAssets()
        {
            var c = DefaultContent.Build();
            c.Database.contentVersion = ContentVersion;
            foreach (var dir in new[] { "Attacks", "Items", "Weapons", "Characters", "Enemies", "Encounters" })
                EnsureFolder($"{DataDir}/{dir}");
            EnsureFolder(ResourcesDir);

            foreach (var a in c.Attacks.Values) AssetDatabase.CreateAsset(a, $"{DataDir}/Attacks/{a.name}.asset");
            foreach (var i in c.Items.Values) AssetDatabase.CreateAsset(i, $"{DataDir}/Items/{i.name}.asset");
            foreach (var w in c.Weapons.Values) AssetDatabase.CreateAsset(w, $"{DataDir}/Weapons/{w.name}.asset");
            foreach (var ch in c.Characters.Values) AssetDatabase.CreateAsset(ch, $"{DataDir}/Characters/{ch.name}.asset");
            foreach (var e in c.Enemies.Values) AssetDatabase.CreateAsset(e, $"{DataDir}/Enemies/{e.name}.asset");
            foreach (var t in c.Encounters.Values) AssetDatabase.CreateAsset(t, $"{DataDir}/Encounters/{t.name}.asset");
            AssetDatabase.CreateAsset(c.Database, DbPath);
            return c.Database;
        }

        // Branche les sprites
        private static void AssignSprites(GameDatabase db)
        {
            string chars = Art + "/Characters/", foes = Art + "/Enemies/", items = Art + "/Items/";

            var characterSprites = new Dictionary<string, string[]>
            {
                { "trochu", new[] { "Trochu_south-east", "Trochu_south", "Trochu_south" } },
                { "docteur_bec", new[] { "DocteurBec_south-east", "DocteurBec_south", "DocteurBec_south" } },
                { "gaspard", new[] { "Gaspard_south-east", "Gaspard_south", "Gaspard_south" } },
                { "gerard", new[] { "Gerard_south-east", "Gerard_south", "Gerard_south" } },
            };
            foreach (var c in db.characters)
            {
                string[] s;
                if (c == null || !characterSprites.TryGetValue(c.id, out s)) continue;
                if (c.battleSprite == null) c.battleSprite = LoadSprite(chars + s[0] + ".png");
                if (c.portrait == null) c.portrait = LoadSprite(chars + s[1] + ".png");
                if (c.mapSprite == null) c.mapSprite = LoadSprite(chars + s[2] + ".png");
                EditorUtility.SetDirty(c);
            }

            var weaponIcons = new Dictionary<string, string>
            {
                { "trochu", "Casque" }, { "docteur_bec", "Scalpel" }, { "gaspard", "Lanterne" },
                { "gerard", "BrasMutant" },
            };
            foreach (var c in db.characters)
            {
                string icon;
                if (c == null || c.weapon == null || !weaponIcons.TryGetValue(c.id, out icon)) continue;
                if (c.weapon.icon == null) c.weapon.icon = LoadSprite(items + icon + ".png");
                EditorUtility.SetDirty(c.weapon);
            }

            var enemySprites = new Dictionary<string, string>
            {
                { "larve", "Larve" }, { "larve_rouillee", "LarveRouillee" }, { "larve_acide", "LarveAcide" },
                { "amas", "Amas" }, { "mere_larve", "MereLarve" }, { "chevalier_englouti", "ChevalierEnglouti" }, { "amalgame", "Amalgame" },
            };
            foreach (var e in db.enemies)
            {
                string s;
                if (e == null || !enemySprites.TryGetValue(e.id, out s)) continue;
                if (e.battleSprite == null) e.battleSprite = LoadSprite(foes + s + ".png");
                if (e.mapSprite == null) e.mapSprite = e.battleSprite;
                EditorUtility.SetDirty(e);
            }

            var itemIcons = new Dictionary<string, string>
            {
                { "potion", "Potion" }, { "grande_potion", "GrandePotion" }, { "ether", "Ether" }, { "pain", "Pain" },
                { "rage", "Rage" }, { "tonique", "Tonique" }, { "cle_rouillee", "Cle" }, { "oeil", "Oeil" }, { "queue", "Queue" },
            };
            foreach (var i in db.items)
            {
                string s;
                if (i == null || !itemIcons.TryGetValue(i.id, out s)) continue;
                if (i.icon == null) i.icon = LoadSprite(items + s + ".png");
                EditorUtility.SetDirty(i);
            }
        }
    }
}
