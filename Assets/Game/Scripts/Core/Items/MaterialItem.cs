using UnityEngine;
using UniQuest.Contracts;

namespace UniQuest.Core
{
    public class MaterialItem : Item
    {
        public MaterialItem(string id, string name, string description, Sprite icon) : base(id, name, description, icon) { }
        public override ItemCategory Category
        {
            get { return ItemCategory.Material; }
        }
    }
}
