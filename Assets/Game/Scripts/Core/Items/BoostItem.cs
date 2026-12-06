using UnityEngine;
using UniQuest.Contracts;

namespace UniQuest.Core
{
    // Augmente une statistique jusqu'à la fin du combat
    public class BoostItem : Consumable
    {
        public StatKind Stat { get; }
        public int Percent { get; }

        public BoostItem(string id, string name, string description, Sprite icon, StatKind stat, int percent)
            : base(id, name, description, icon)
        {
            Stat = stat;
            Percent = percent;
        }

        public override ItemCategory Category
        {
            get { return ItemCategory.Boost; }
        }

        public override bool UsableInFight
        {
            get { return true; }
        }

        public override bool CanUseOn(Character target, bool inFight)
        {
            return inFight && target != null && !target.IsKO;
        }

        public override ItemUseResult Apply(Character target)
        {
            target.AddBoost(Stat, Percent);
            return new ItemUseResult { Success = true, Message = $"{StatName(Stat)} de {target.Name} augmente !" };
        }

        public static string StatName(StatKind stat)
        {
            switch (stat)
            {
                case StatKind.Attack: return "L'attaque";
                case StatKind.Defense: return "La défense";
                case StatKind.Speed: return "La vitesse";
                case StatKind.Accuracy: return "La précision";
                default: return "La vitalité";
            }
        }
    }
}
