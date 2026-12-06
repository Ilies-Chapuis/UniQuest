using System.Collections.Generic;
using UnityEngine;
using UniQuest.Core;

namespace UniQuest.Data
{
    // Tout le contenu du jeu
    public class DefaultContent
    {
        public GameDatabase Database;
        public readonly Dictionary<string, AttackData> Attacks = new Dictionary<string, AttackData>();
        public readonly Dictionary<string, ItemData> Items = new Dictionary<string, ItemData>();
        public readonly Dictionary<string, WeaponData> Weapons = new Dictionary<string, WeaponData>();
        public readonly Dictionary<string, CharacterData> Characters = new Dictionary<string, CharacterData>();
        public readonly Dictionary<string, EnemyData> Enemies = new Dictionary<string, EnemyData>();
        public readonly Dictionary<string, EncounterTable> Encounters = new Dictionary<string, EncounterTable>();

        public static DefaultContent Build()
        {
            var c = new DefaultContent();
            c.BuildItems();
            c.BuildAttacks();
            c.BuildWeapons();
            c.BuildCharacters();
            c.BuildEnemies();
            c.BuildEncounters();
            c.BuildDatabase();
            return c;
        }

        private void BuildItems()
        {
            Item("potion", "Potion de vie", ItemKind.HealthPotion, 35, "Rend 35 PV. Goût de fer et de fraise.").price = 20;
            Item("grande_potion", "Grande potion", ItemKind.HealthPotion, 90, "Rend 90 PV. Il vaut mieux ne pas savoir ce qu'il y a dedans.").price = 55;
            Item("ether", "Potion de mana", ItemKind.ManaPotion, 15, "Rend 15 PM.").price = 30;
            Item("pain", "Pain rassis", ItemKind.Snack, 12, "Rend 12 PV. Craque sous la dent.").price = 6;
            Item("rage", "Élixir de rage", ItemKind.Boost, 30, "Attaque +30 % jusqu'à la fin du combat.", StatKind.Attack).price = 45;
            Item("tonique", "Tonique de fer", ItemKind.Boost, 30, "Défense +30 % jusqu'à la fin du combat.", StatKind.Defense).price = 45;
            Item("cle_rouillee", "Clé rouillée", ItemKind.Key, 0, "Ouvre un coffre verrouillé, quelque part dans la forêt.");
            Item("oeil", "Œil de larve", ItemKind.Material, 0, "Il vous regarde encore. Sert à améliorer une arme.");
            Item("queue", "Queue de larve", ItemKind.Material, 0, "Gluante. Sert à améliorer une arme.");
        }

        private ItemData Item(string id, string name, ItemKind kind, int amount, string description, StatKind stat = StatKind.Attack)
        {
            var i = ScriptableObject.CreateInstance<ItemData>();
            i.name = "Item_" + id;
            i.id = id;
            i.displayName = name;
            i.kind = kind;
            i.amount = amount;
            i.description = description;
            i.boostedStat = stat;
            Items[id] = i;
            return i;
        }

        private void BuildAttacks()
        {
            Atk("coup_de_casque", "Coup de casque", AttackKind.Physical, ElementType.Fer, 40, 92, 10, 0, 1,
                "Il tape avec son casque. Personne ne sait pourquoi ça marche.");
            Atk("charge_maladroite", "Charge maladroite", AttackKind.Physical, ElementType.Neutre, 70, 65, 25, 0, 3,
                "Énorme si elle touche. Elle touche rarement.");
            Atk("cri_de_panique", "Cri de panique", AttackKind.Magic, ElementType.Fer, 58, 90, 10, 6, 5,
                "Un hurlement si strident que le métal vibre.");

            Atk("coup_de_scalpel", "Coup de scalpel", AttackKind.Physical, ElementType.Alchimie, 32, 98, 15, 0, 1,
                "Précis. Très précis. Trop précis.");
            Atk("remede_douteux", "Remède douteux", AttackKind.Healing, ElementType.Alchimie, 25, 100, 0, 6, 1,
                "Soigne le lanceur. Effets secondaires non garantis.");
            Atk("nuage_de_rouille", "Nuage de rouille", AttackKind.Magic, ElementType.Alchimie, 48, 95, 10, 7, 2,
                "Fait rouiller tout ce qui est en fer.");
            Atk("saignee", "Saignée", AttackKind.Magic, ElementType.Alchimie, 72, 90, 15, 12, 6,
                "La médecine d'autrefois avait ses méthodes.");

            Atk("coup_de_lanterne", "Coup de lanterne", AttackKind.Physical, ElementType.Lumiere, 28, 95, 10, 0, 1,
                "Ça éclaire et ça cogne.");
            Atk("eclat_de_lanterne", "Éclat de lanterne", AttackKind.Magic, ElementType.Lumiere, 50, 95, 10, 7, 1,
                "La lumière brûle les chairs.");
            Atk("aube", "Aube", AttackKind.Magic, ElementType.Lumiere, 92, 90, 10, 18, 5,
                "Le soleil se lève. Les larves détestent ça.");

            Atk("gifle_amicale", "Gifle amicale", AttackKind.Physical, ElementType.Neutre, 34, 95, 10, 0, 1,
                "Avec la main normale. Il s'excuse après.");
            Atk("regard_du_bras", "Regard du bras", AttackKind.Magic, ElementType.Chair, 52, 92, 10, 7, 2,
                "Les yeux de son bras fixent l'ennemi. Tout le monde est mal à l'aise.");
            Atk("bras_qui_gigote", "Bras qui gigote", AttackKind.Physical, ElementType.Chair, 66, 80, 20, 0, 3,
                "Il ne le contrôle pas vraiment. Ça fait très mal quand même.");

            Atk("morsure", "Morsure", AttackKind.Physical, ElementType.Chair, 30, 92, 10, 0, 1, "");
            Atk("crachat", "Crachat", AttackKind.Physical, ElementType.Neutre, 22, 100, 5, 0, 1, "");
            Atk("morsure_ferreuse", "Morsure ferreuse", AttackKind.Physical, ElementType.Fer, 32, 90, 10, 0, 1, "");
            Atk("jet_acide", "Jet d'acide", AttackKind.Physical, ElementType.Alchimie, 34, 90, 10, 0, 1, "");

            Atk("taillade", "Taillade", AttackKind.Physical, ElementType.Chair, 45, 90, 10, 0, 1, "");
            Atk("etreinte", "Étreinte", AttackKind.Physical, ElementType.Neutre, 62, 75, 15, 0, 1, "");

            Atk("ponte", "Ponte", AttackKind.Physical, ElementType.Chair, 42, 95, 10, 0, 1, "");
            Atk("ruee", "Ruée", AttackKind.Physical, ElementType.Neutre, 66, 80, 15, 0, 1, "");
            Atk("regeneration", "Régénération", AttackKind.Healing, ElementType.Chair, 35, 100, 0, 12, 1, "");

            Atk("lame_noyee", "Lame noyée", AttackKind.Physical, ElementType.Fer, 55, 92, 10, 0, 1, "");
            Atk("charge_englouti", "Charge du noyé", AttackKind.Physical, ElementType.Neutre, 75, 75, 20, 0, 1, "");
            Atk("armure_de_vase", "Armure de vase", AttackKind.Healing, ElementType.Fer, 35, 100, 0, 10, 1, "");

            Atk("deluge_de_chair", "Déluge de chair", AttackKind.Physical, ElementType.Chair, 70, 85, 15, 0, 1, "");
            Atk("cent_regards", "Cent regards", AttackKind.Magic, ElementType.Chair, 60, 95, 10, 8, 1, "");
            Atk("absorption", "Absorption", AttackKind.Healing, ElementType.Chair, 50, 100, 0, 14, 1, "");
        }

        private void Atk(string id, string name, AttackKind kind, ElementType type, int power, int accuracy,
                         int crit, int mana, int unlock, string description)
        {
            var a = ScriptableObject.CreateInstance<AttackData>();
            a.name = "Attack_" + id;
            a.displayName = name;
            a.kind = kind;
            a.type = type;
            a.power = power;
            a.accuracy = accuracy;
            a.critChance = crit;
            a.manaCost = mana;
            a.unlockLevel = unlock;
            a.description = description;
            Attacks[id] = a;
        }

        private AttackData[] AtkList(params string[] ids)
        {
            var list = new AttackData[ids.Length];
            for (int i = 0; i < ids.Length; i++) list[i] = Attacks[ids[i]];
            return list;
        }

        private void BuildWeapons()
        {
            Weapon("casque", "Casque de Trochu");
            Weapon("scalpel", "Scalpel rouillé");
            Weapon("lanterne", "Lanterne ébréchée");
            Weapon("bras_mutant", "Bras mutant de Gérard");
        }

        private void Weapon(string id, string name)
        {
            var w = ScriptableObject.CreateInstance<WeaponData>();
            w.name = "Weapon_" + id;
            w.displayName = name;
            w.baseAttackBonus = 4;
            w.attackBonusPerUpgrade = 3;
            w.maxUpgrade = 5;
            w.upgradeCost = new[]
            {
                new ItemCost { item = Items["oeil"], quantity = 2 },
                new ItemCost { item = Items["queue"], quantity = 1 },
            };
            Weapons[id] = w;
        }

        private void BuildCharacters()
        {
            Character("trochu", "Trochu", ElementType.Fer,
                new StatBlock(62, 12, 14, 13, 9, 88), new StatBlock(9, 2, 2, 2, 1, 0),
                Weapons["casque"], "coup_de_casque", "charge_maladroite", "cri_de_panique");

            Character("docteur_bec", "Docteur Bec", ElementType.Alchimie,
                new StatBlock(48, 30, 11, 10, 12, 96), new StatBlock(6, 4, 2, 1, 1, 0),
                Weapons["scalpel"], "coup_de_scalpel", "remede_douteux", "nuage_de_rouille", "saignee");

            Character("gaspard", "Gaspard", ElementType.Lumiere,
                new StatBlock(42, 40, 10, 8, 11, 90), new StatBlock(5, 5, 2, 1, 1, 0),
                Weapons["lanterne"], "coup_de_lanterne", "eclat_de_lanterne", "aube");

            Character("gerard", "Gérard", ElementType.Chair,
                new StatBlock(72, 18, 14, 13, 8, 88), new StatBlock(10, 2, 2, 2, 1, 0),
                Weapons["bras_mutant"], "gifle_amicale", "regard_du_bras", "bras_qui_gigote");
        }

        private void Character(string id, string name, ElementType type, StatBlock stats, StatBlock growth,
                               WeaponData weapon, params string[] attacks)
        {
            var c = ScriptableObject.CreateInstance<CharacterData>();
            c.name = "Character_" + id;
            c.id = id;
            c.displayName = name;
            c.type = type;
            c.startLevel = 1;
            c.baseStats = stats;
            c.growth = growth;
            c.weapon = weapon;
            c.attacks = AtkList(attacks);
            Characters[id] = c;
        }

        private void BuildEnemies()
        {
            var amas = Enemy("amas", "Amas évolué", ElementType.Chair, 6, new StatBlock(120, 10, 20, 12, 10, 90),
                EnemyBrainKind.Aggressive, 55, AtkList("taillade", "etreinte"));
            amas.goldReward = 25;
            amas.isElite = true;
            amas.drops = new[] { Drop("oeil", 100, 1, 2), Drop("queue", 80, 1, 2), Drop("potion", 30, 1, 1) };

            var larve = Enemy("larve", "Larve mutante", ElementType.Chair, 2, new StatBlock(40, 0, 10, 8, 8, 88),
                EnemyBrainKind.Random, 18, AtkList("morsure", "crachat"));
            larve.goldReward = 6;
            larve.drops = new[] { Drop("oeil", 60, 1, 1), Drop("queue", 30, 1, 1), Drop("pain", 15, 1, 1) };
            larve.evolvesInto = amas;
            larve.evolveAfterRounds = 3;

            var rouillee = Enemy("larve_rouillee", "Larve rouillée", ElementType.Fer, 3, new StatBlock(46, 0, 11, 11, 7, 88),
                EnemyBrainKind.Random, 22, AtkList("morsure_ferreuse", "crachat"));
            rouillee.goldReward = 8;
            rouillee.drops = new[] { Drop("queue", 50, 1, 1), Drop("oeil", 30, 1, 1), Drop("tonique", 10, 1, 1) };
            rouillee.evolvesInto = amas;
            rouillee.evolveAfterRounds = 4;

            var acide = Enemy("larve_acide", "Larve acide", ElementType.Alchimie, 4, new StatBlock(44, 0, 12, 9, 11, 90),
                EnemyBrainKind.Aggressive, 26, AtkList("jet_acide", "morsure"));
            acide.goldReward = 10;
            acide.drops = new[] { Drop("oeil", 50, 1, 2), Drop("ether", 15, 1, 1), Drop("rage", 10, 1, 1) };

            var mere = Enemy("mere_larve", "Mère-Larve", ElementType.Chair, 10, new StatBlock(240, 24, 33, 15, 10, 92),
                EnemyBrainKind.Boss, 160, AtkList("ponte", "ruee", "regeneration"));
            mere.isBoss = true;
            mere.goldReward = 200;
            mere.drops = new[] { Drop("grande_potion", 100, 2, 2), Drop("oeil", 100, 3, 3) };

            // Le boss final : les Amas du Nid fondus ensemble
            var amalgame = Enemy("amalgame", "L'Amalgame", ElementType.Chair, 12, new StatBlock(320, 50, 32, 17, 9, 94),
                EnemyBrainKind.Boss, 400, AtkList("deluge_de_chair", "cent_regards", "etreinte", "absorption"));
            amalgame.isBoss = true;
            amalgame.goldReward = 500;
            amalgame.drops = new[] { Drop("grande_potion", 100, 3, 3) };

            var chevalier = Enemy("chevalier_englouti", "Chevalier Englouti", ElementType.Fer, 8, new StatBlock(185, 20, 25, 15, 11, 92),
                EnemyBrainKind.Boss, 120, AtkList("lame_noyee", "charge_englouti", "armure_de_vase"));
            chevalier.isBoss = true;
            chevalier.goldReward = 120;
            chevalier.drops = new[] { Drop("grande_potion", 100, 1, 1), Drop("rage", 100, 1, 1), Drop("queue", 100, 2, 2) };
        }

        private EnemyData Enemy(string id, string name, ElementType type, int level, StatBlock stats,
                                EnemyBrainKind brain, int xp, AttackData[] attacks)
        {
            var e = ScriptableObject.CreateInstance<EnemyData>();
            e.name = "Enemy_" + id;
            e.id = id;
            e.displayName = name;
            e.type = type;
            e.level = level;
            e.stats = stats;
            e.brain = brain;
            e.xpReward = xp;
            e.attacks = attacks;
            Enemies[id] = e;
            return e;
        }

        private DropEntry Drop(string itemId, int chance, int min, int max)
        {
            return new DropEntry { item = Items[itemId], chance = chance, min = min, max = max };
        }

        private void BuildEncounters()
        {
            Table("foret", 9, 4, 1, 2, 35,
                new EncounterEntry { enemy = Enemies["larve"], weight = 60 },
                new EncounterEntry { enemy = Enemies["larve_rouillee"], weight = 30 },
                new EncounterEntry { enemy = Enemies["larve_acide"], weight = 10 });

            Table("marais", 11, 4, 1, 3, 50,
                new EncounterEntry { enemy = Enemies["larve"], weight = 25 },
                new EncounterEntry { enemy = Enemies["larve_rouillee"], weight = 25 },
                new EncounterEntry { enemy = Enemies["larve_acide"], weight = 35 },
                new EncounterEntry { enemy = Enemies["amas"], weight = 15 });
        }

        private void Table(string id, int chance, int minSteps, int minGroup, int maxGroup, int extraChance, params EncounterEntry[] entries)
        {
            var t = ScriptableObject.CreateInstance<EncounterTable>();
            t.name = "Encounters_" + id;
            t.chancePerStep = chance;
            t.minStepsBetween = minSteps;
            t.entries = entries;
            t.minGroup = minGroup;
            t.maxGroup = maxGroup;
            t.extraChance = extraChance;
            Encounters[id] = t;
        }

        private void BuildDatabase()
        {
            var db = ScriptableObject.CreateInstance<GameDatabase>();
            db.name = "GameDatabase";
            db.characters = new List<CharacterData>(Characters.Values).ToArray();
            db.enemies = new List<EnemyData>(Enemies.Values).ToArray();
            db.items = new List<ItemData>(Items.Values).ToArray();
            db.startingParty = new[] { Characters["trochu"] };
            db.startingItems = new[]
            {
                new ItemCost { item = Items["potion"], quantity = 3 },
                new ItemCost { item = Items["pain"], quantity = 2 },
            };
            Database = db;
        }
    }
}
