using UnityEngine;
using UniQuest.Contracts;

namespace UniQuest.Core
{
    public class ManaPotion : Consumable
    {
        public int Amount { get; }

        public ManaPotion(string id, string name, string description, Sprite icon, int amount)
            : base(id, name, description, icon) { Amount = amount; }

        public override ItemCategory Category
        {
            get { return ItemCategory.Heal; }
        }

        public override bool UsableInFight
        {
            get { return true; }
        }

        public override bool UsableOutsideFight
        {
            get { return true; }
        }

        public override bool CanUseOn(Character target, bool inFight)
        {
            return target != null && !target.IsKO && target.MaxMP > 0 && target.CurrentMP < target.MaxMP;
        }

        public override ItemUseResult Apply(Character target)
        {
            int gained = target.RestoreMana(Amount);
            return new ItemUseResult { Success = true, MPGained = gained,
                                       Message = $"{target.Name} récupère {gained} PM." };
        }
    }
}
