using UniQuest.Contracts;

namespace UniQuest.Core
{
    // Un sort de soin
    public class HealingSpell : MagicAttack
    {
        public override bool TargetsSelf
        {
            get { return true; }
        }

        public HealingSpell(string name, ElementType type, int power, int manaCost,
                            int unlockLevel = 1, string description = "")
            : base(name, type, power, 100, 0, manaCost, unlockLevel, description) { }

        public int HealAmount(Character user)
        {
            return Power + user.Attack / 2;
        }
    }
}
