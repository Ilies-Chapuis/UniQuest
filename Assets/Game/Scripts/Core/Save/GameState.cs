using System;
using System.Collections.Generic;
using System.Globalization;
using UniQuest.Data;

namespace UniQuest.Core
{
    // L'état complet d'une partie en cours
    public class GameState
    {
        public GameDatabase Database { get; }
        public Party Party { get; } = new Party();
        public Inventory Inventory { get; } = new Inventory();
        public SeededRandom Rng { get; private set; }
        public int Seed
        {
            get { return Rng.Seed; }
        }

        public string ZoneName = "";
        public int PlayerX;
        public int PlayerY;
        public int FacingX;
        public int FacingY = -1;
        public int StepsSinceEncounter;
        public int EncounterDraws;
        public float PlayTimeSeconds;

        public bool HasPosition;

        private readonly HashSet<string> openedChests = new HashSet<string>();
        private readonly HashSet<string> defeatedMapEnemies = new HashSet<string>();
        private readonly HashSet<string> flags = new HashSet<string>();

        private GameState(GameDatabase database, SeededRandom rng)
        {
            Database = database;
            Rng = rng;
        }

        public static GameState NewGame(GameDatabase database, int seed)
        {
            var state = new GameState(database, new SeededRandom(seed));
            foreach (var c in database.startingParty)
                if (c != null) state.Party.Add(new PlayerCharacter(c));
            foreach (var i in database.startingItems)
                if (i.item != null) state.Inventory.Add(i.item, i.quantity);
            return state;
        }

        public bool IsChestOpened(string id)
        {
            return openedChests.Contains(id);
        }

        public void MarkChestOpened(string id)
        {
            openedChests.Add(id);
        }

        public bool IsMapEnemyDefeated(string id)
        {
            return defeatedMapEnemies.Contains(id);
        }

        public void MarkMapEnemyDefeated(string id)
        {
            defeatedMapEnemies.Add(id);
        }

        public bool HasFlag(string flag)
        {
            return flags.Contains(flag);
        }

        public void SetFlag(string flag)
        {
            flags.Add(flag);
        }

        // Ajoute un perso à l'équipe
        public bool Recruit(CharacterData data)
        {
            if (data == null || Party.Contains(data.id)) return false;
            return Party.Add(new PlayerCharacter(data));
        }

        public SaveData ToSaveData()
        {
            var save = new SaveData
            {
                seed = Rng.Seed,
                rngState = Rng.State.ToString(CultureInfo.InvariantCulture),
                zoneName = ZoneName,
                playerX = PlayerX,
                playerY = PlayerY,
                facingX = FacingX,
                facingY = FacingY,
                stepsSinceEncounter = StepsSinceEncounter,
                encounterDraws = EncounterDraws,
                playTimeSeconds = PlayTimeSeconds,
                savedAtIso = DateTime.Now.ToString("o", CultureInfo.InvariantCulture),
            };

            foreach (var m in Party.PlayerMembers)
                save.party.Add(new MemberSave
                {
                    id = m.Data.id,
                    name = m.Name,
                    level = m.Level,
                    xp = m.CurrentXP,
                    hp = m.CurrentHP,
                    mp = m.CurrentMP,
                    weaponLevel = WeaponLevelOf(m),
                });

            foreach (var s in Inventory.Slots)
                save.inventory.Add(new ItemSave { id = s.Data.id, quantity = s.Quantity });
            save.gold = Inventory.Gold;

            save.openedChests.AddRange(openedChests);
            save.defeatedMapEnemies.AddRange(defeatedMapEnemies);
            save.flags.AddRange(flags);
            return save;
        }

        // Reconstruit une partie depuis une sauvegarde
        // Niveau d'amélioration de l'arme (0 sans arme)
        private static int WeaponLevelOf(PlayerCharacter m)
        {
            if (m.WeaponInstance == null)
            {
                return 0;
            }
            return m.WeaponInstance.UpgradeLevel;
        }

        public static GameState FromSaveData(GameDatabase database, SaveData save)
        {
            ulong rngState;
            // Le hasard reprend là où il en était, sinon depuis la seed
            SeededRandom rng;
            if (ulong.TryParse(save.rngState, NumberStyles.Integer, CultureInfo.InvariantCulture, out rngState))
            {
                rng = new SeededRandom(save.seed, rngState);
            }
            else
            {
                rng = new SeededRandom(save.seed);
            }

            var state = new GameState(database, rng)
            {
                ZoneName = save.zoneName ?? "",
                PlayerX = save.playerX,
                PlayerY = save.playerY,
                FacingX = save.facingX,
                FacingY = save.facingY,
                StepsSinceEncounter = save.stepsSinceEncounter,
                EncounterDraws = save.encounterDraws,
                PlayTimeSeconds = save.playTimeSeconds,
                HasPosition = true,
            };

            foreach (var m in save.party)
            {
                var data = database.FindCharacter(m.id);
                if (data == null) continue;
                var member = new PlayerCharacter(data, m.level, m.weaponLevel);
                member.RestoreProgress(m.xp, m.hp, m.mp);
                state.Party.Add(member);
            }

            foreach (var i in save.inventory)
            {
                var data = database.FindItem(i.id);
                if (data != null) state.Inventory.Add(data, i.quantity);
            }
            state.Inventory.SetGold(save.gold);

            foreach (var id in save.openedChests) state.openedChests.Add(id);
            foreach (var id in save.defeatedMapEnemies) state.defeatedMapEnemies.Add(id);
            foreach (var f in save.flags) state.flags.Add(f);
            return state;
        }

        // Résumé de l'équipe pour le menu de sauvegarde
        public static string PartySummary(SaveData save)
        {
            var parts = new List<string>();
            foreach (var m in save.party)
            {
                string name = m.name;
                if (string.IsNullOrEmpty(name))
                {
                    name = Capitalize(m.id);
                }
                parts.Add($"{name} Niv. {m.level}");
            }
            return string.Join(" · ", parts.ToArray());
        }

        private static string Capitalize(string id)
        {
            if (string.IsNullOrEmpty(id)) return "?";
            return char.ToUpperInvariant(id[0]) + id.Substring(1).Replace('_', ' ');
        }
    }
}
