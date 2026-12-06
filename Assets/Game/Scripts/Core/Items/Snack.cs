using UnityEngine;
using UniQuest.Contracts;

namespace UniQuest.Core
{
    // Un en-cas : soigne moins
    public class Snack : HealthPotion
    {
        public Snack(string id, string name, string description, Sprite icon, int amount)
            : base(id, name, description, icon, amount) { }

        public override ItemCategory Category
        {
            get { return ItemCategory.Snack; }
        }
    }
}
