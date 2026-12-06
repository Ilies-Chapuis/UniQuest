using UniQuest.Contracts;

namespace UniQuest.Core
{
    // Une attaque physique
    public class Attack : IAttackInfo
    {
        public string Name { get; }
        public ElementType Type { get; }
        public int Power { get; }
        public int Accuracy { get; }
        public int CritChance { get; }
        public int UnlockLevel { get; }
        public string Description { get; }

        public string TypeName
        {
            get { return Type.DisplayName(); }
        }

        public virtual int ManaCost
        {
            get { return 0; }
        }

        public virtual bool IsMagic
        {
            get { return false; }
        }

        public virtual bool TargetsSelf
        {
            get { return false; }
        }

        public Attack(string name, ElementType type, int power, int accuracy, int critChance,
                      int unlockLevel = 1, string description = "")
        {
            Name = name;
            Type = type;
            Power = power;
            Accuracy = accuracy;
            CritChance = critChance;
            if (unlockLevel < 1)
            {
                UnlockLevel = 1;
            }
            else
            {
                UnlockLevel = unlockLevel;
            }
            Description = description ?? "";
        }

        // Le personnage peut-il lancer cette attaque maintenant ?
        public virtual bool CanBeUsedBy(Character user)
        {
            return user != null && !user.IsKO && user.Level >= UnlockLevel;
        }

        // Paie le coût de l'attaque
        public virtual void PayCost(Character user) { }
    }
}
