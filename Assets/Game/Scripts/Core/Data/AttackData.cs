using UnityEngine;
using UniQuest.Core;

namespace UniQuest.Data
{
    // Fiche d'une attaque, modifiable dans l'éditeur
    [CreateAssetMenu(menuName = "UniQuest/Attaque", fileName = "Attack_")]
    public class AttackData : ScriptableObject
    {
        public string displayName = "Attaque";
        public AttackKind kind = AttackKind.Physical;
        public ElementType type = ElementType.Neutre;
        [Tooltip("Puissance de base (soin : PV rendus de base)")]
        public int power = 30;
        [Range(0, 100)] public int accuracy = 95;
        [Range(0, 100)] public int critChance = 10;
        [Tooltip("Coût en PM (ignoré pour une attaque physique)")]
        public int manaCost = 0;
        [Tooltip("Niveau à partir duquel le perso peut l'utiliser")]
        public int unlockLevel = 1;
        [TextArea] public string description = "";

        // Crée l'attaque de jeu
        public Attack CreateAttack()
        {
            switch (kind)
            {
                case AttackKind.Magic:
                    return new MagicAttack(displayName, type, power, accuracy, critChance, manaCost, unlockLevel, description);
                case AttackKind.Healing:
                    return new HealingSpell(displayName, type, power, manaCost, unlockLevel, description);
                default:
                    return new Attack(displayName, type, power, accuracy, critChance, unlockLevel, description);
            }
        }
    }
}
