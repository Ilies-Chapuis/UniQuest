using UnityEngine;
using UniQuest.Contracts;

namespace UniQuest.Core
{
    // Base de tous les objets
    public abstract class Item
    {
        public string Id { get; }
        public string Name { get; }
        public string Description { get; }
        public Sprite Icon { get; }

        public abstract ItemCategory Category { get; }
        public virtual bool UsableInFight
        {
            get { return false; }
        }

        public virtual bool UsableOutsideFight
        {
            get { return false; }
        }

        public virtual bool NeedsTarget
        {
            get { return false; }
        }

        protected Item(string id, string name, string description, Sprite icon)
        {
            Id = id;
            Name = name;
            Description = description ?? "";
            Icon = icon;
        }
    }
}
