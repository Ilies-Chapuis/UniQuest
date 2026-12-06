using UnityEngine;
using UniQuest.Core;

namespace UniQuest.Data
{
    // Fiche d'un membre de l'équipe
    [CreateAssetMenu(menuName = "UniQuest/Personnage", fileName = "Character_")]
    public class CharacterData : ScriptableObject
    {
        [Tooltip("Identifiant unique utilisé dans les sauvegardes. Ne pas changer après coup.")]
        public string id = "trochu";
        public string displayName = "Trochu";
        public ElementType type = ElementType.Fer;
        public int startLevel = 1;

        [Header("Statistiques")]
        [Tooltip("Stats au niveau 1")]
        public StatBlock baseStats = new StatBlock(60, 10, 14, 12, 10, 90);
        [Tooltip("Ce qui est ajouté à chaque niveau")]
        public StatBlock growth = new StatBlock(8, 2, 2, 2, 1, 0);

        [Header("Combat")]
        [Tooltip("Toutes les attaques, débloquées ou non (voir unlockLevel de chaque attaque)")]
        public AttackData[] attacks = new AttackData[0];
        [Tooltip("Optionnel : arme améliorable")]
        public WeaponData weapon;

        [Header("Visuels")]
        public Sprite battleSprite;
        [Tooltip("Vide = battleSprite")]
        public Sprite portrait;
        [Tooltip("Sprite sur la carte (vide = battleSprite)")]
        public Sprite mapSprite;
    }
}
