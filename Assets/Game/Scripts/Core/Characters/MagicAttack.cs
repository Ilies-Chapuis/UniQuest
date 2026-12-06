using UniQuest.Contracts;

namespace UniQuest.Core
{
    // Un sort
    public class MagicAttack : Attack
    {
        private readonly int manaCost;

        public override int ManaCost
        {
            get { return manaCost; }
        }

        public override bool IsMagic
        {
            get { return true; }
        }

        public MagicAttack(string name, ElementType type, int power, int accuracy, int critChance,
                           int manaCost, int unlockLevel = 1, string description = "")
            : base(name, type, power, accuracy, critChance, unlockLevel, description)
        {
            if (manaCost < 0)
            {
                this.manaCost = 0;
            }
            else
            {
                this.manaCost = manaCost;
            }
        }

        public override bool CanBeUsedBy(Character user)
        {
            return base.CanBeUsedBy(user) && user.CurrentMP >= ManaCost;
        }

        public override void PayCost(Character user)
        {
            user.SpendMana(ManaCost);
        }
    }
}
