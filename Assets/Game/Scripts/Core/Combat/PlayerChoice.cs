using System.Collections.Generic;
using UnityEngine;
using UniQuest.Contracts;
using UniQuest.Data;

namespace UniQuest.Core
{
    // Le choix du joueur pour ce tour
    public struct PlayerChoice
    {
        public ChoiceKind Kind;
        public Attack Attack;
        public IItemInfo Item;
        public PlayerCharacter Member;
        public Enemy Target;

        public static PlayerChoice UseAttack(Attack a, Enemy target = null)
        {
            return new PlayerChoice { Kind = ChoiceKind.Attack, Attack = a, Target = target };
        }

        public static PlayerChoice UseItem(IItemInfo i)
        {
            return new PlayerChoice { Kind = ChoiceKind.Item, Item = i };
        }

        public static PlayerChoice SwitchTo(PlayerCharacter m)
        {
            return new PlayerChoice { Kind = ChoiceKind.Switch, Member = m };
        }

        public static PlayerChoice Flee()
        {
            return new PlayerChoice { Kind = ChoiceKind.Flee };
        }
    }
}
