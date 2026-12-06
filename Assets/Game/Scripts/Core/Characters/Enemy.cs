using System.Collections.Generic;
using UniQuest.Data;

namespace UniQuest.Core
{
    // Un ennemi
    public class Enemy : Character
    {
        public EnemyData Data { get; private set; }
        public EnemyBrain Brain { get; private set; }

        public bool IsElite
        {
            get { return Data.isElite || Data.isBoss; }
        }

        public bool IsBoss
        {
            get { return Data.isBoss; }
        }

        public int XPReward
        {
            get { return Data.xpReward; }
        }

        public int GoldReward
        {
            get { return Data.goldReward; }
        }

        public int RoundsSurvived { get; private set; }

        // Elle peut muer : elle a une forme suivante et elle est debout
        public bool CanEvolve
        {
            get { return Data.evolvesInto != null && !IsKO; }
        }

        // Elle doit muer : elle a tenu assez de tours
        public bool ShouldEvolve
        {
            get { return CanEvolve && RoundsSurvived >= Data.evolveAfterRounds; }
        }

        public Enemy(EnemyData data) : base(data.displayName, data.type, data.level, data.stats)
        {
            Load(data);
        }

        public string NameSuffix { get; private set; } = "";

        public void SetNameSuffix(string suffix)
        {
            if (suffix == null)
            {
                suffix = "";
            }
            NameSuffix = suffix;
            Name = Data.displayName + NameSuffix;
        }

        private void Load(EnemyData data)
        {
            Data = data;
            Name = data.displayName + NameSuffix;
            Type = data.type;
            Level = data.level;
            BattleSprite = data.battleSprite;
            Portrait = data.battleSprite;
            Brain = EnemyBrain.Create(data.brain);

            attacks.Clear();
            foreach (AttackData a in data.attacks)
            {
                if (a != null)
                {
                    attacks.Add(a.CreateAttack());
                }
            }
        }

        public void EndRound()
        {
            RoundsSurvived++;
        }

        // La larve mue
        public bool Evolve()
        {
            if (!CanEvolve) return false;
            EnemyData next = Data.evolvesInto;
            Load(next);
            RoundsSurvived = 0;
            ApplyNewStats(next.stats, false);   // false : elle repart avec tous ses PV
            RaiseLevelChanged();
            return true;
        }

        // Tire le butin au hasard
        public List<KeyValuePair<ItemData, int>> RollDrops(IRandom rng)
        {
            List<KeyValuePair<ItemData, int>> result = new List<KeyValuePair<ItemData, int>>();
            foreach (DropEntry d in Data.drops)
            {
                if (d.item == null || !rng.Chance(d.chance))
                {
                    continue;
                }

                // Au moins 1 objet, et max jamais plus petit que min
                int min = d.min;
                if (min < 1)
                {
                    min = 1;
                }
                int max = d.max;
                if (max < min)
                {
                    max = min;
                }
                result.Add(new KeyValuePair<ItemData, int>(d.item, rng.Range(min, max + 1)));
            }
            return result;
        }
    }
}
