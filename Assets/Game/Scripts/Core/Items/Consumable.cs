using UnityEngine;
using UniQuest.Contracts;

namespace UniQuest.Core
{
    // Un objet qu'on consomme sur un personnage
    public abstract class Consumable : Item
    {
        protected Consumable(string id, string name, string description, Sprite icon)
            : base(id, name, description, icon) { }

        public override bool NeedsTarget
        {
            get { return true; }
        }

        // Peut-on l'utiliser sur ce perso ?
        public abstract bool CanUseOn(Character target, bool inFight);

        // Applique l'effet
        public abstract ItemUseResult Apply(Character target);
    }
}
