using UnityEngine;
using UniQuest.Contracts;

namespace UniQuest.Core
{
    public class HealthPotion : Consumable
    {
        public int Amount { get; }

        public HealthPotion(string id, string name, string description, Sprite icon, int amount)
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
            return target != null && !target.IsKO && target.CurrentHP < target.MaxHP;
        }

        public override ItemUseResult Apply(Character target)
        {
            int gained = target.Heal(Amount);
            return new ItemUseResult { Success = true, HPGained = gained };
        }
    }
}
