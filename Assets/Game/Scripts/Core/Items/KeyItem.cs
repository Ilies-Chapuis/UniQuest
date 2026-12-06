using UnityEngine;
using UniQuest.Contracts;

namespace UniQuest.Core
{
    public class KeyItem : Item
    {
        public KeyItem(string id, string name, string description, Sprite icon) : base(id, name, description, icon) { }
        public override ItemCategory Category
        {
            get { return ItemCategory.Key; }
        }
    }
}
