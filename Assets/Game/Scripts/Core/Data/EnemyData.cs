using System;
using UnityEngine;
using UniQuest.Core;

namespace UniQuest.Data
{
    // Fiche d'un ennemi
    [CreateAssetMenu(menuName = "UniQuest/Ennemi", fileName = "Enemy_")]
    public class EnemyData : ScriptableObject
    {
        public string id = "larve";
        public string displayName = "Larve mutante";
        public ElementType type = ElementType.Chair;
        public int level = 3;
        public StatBlock stats = new StatBlock(50, 0, 14, 8, 8, 90);
        public AttackData[] attacks = new AttackData[0];
        public EnemyBrainKind brain = EnemyBrainKind.Random;

        [Header("Rang")]
        [Tooltip("Ennemi évolué : mis en avant par l'UI")]
        public bool isElite;
        [Tooltip("Boss : impossible de fuir")]
        public bool isBoss;

        [Header("Récompenses")]
        public int xpReward = 20;
        [Tooltip("Or gagné quand on bat cet ennemi")]
        public int goldReward = 5;
        public DropEntry[] drops = new DropEntry[0];

        [Header("Évolution (larve → amas)")]
        [Tooltip("Vide = n'évolue pas")]
        public EnemyData evolvesInto;
        [Tooltip("Nombre de tours à survivre avant d'évoluer")]
        public int evolveAfterRounds = 3;

        [Header("Visuels")]
        public Sprite battleSprite;
        [Tooltip("Sprite sur la carte (ennemis visibles et boss). Vide = battleSprite")]
        public Sprite mapSprite;
    }
}
