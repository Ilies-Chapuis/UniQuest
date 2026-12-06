using System.Collections.Generic;
using UnityEngine;

namespace UniQuest.Data
{
    // Le "catalogue" du jeu
    [CreateAssetMenu(menuName = "UniQuest/Base de données du jeu", fileName = "GameDatabase")]
    public class GameDatabase : ScriptableObject
    {
        public CharacterData[] characters = new CharacterData[0];
        public EnemyData[] enemies = new EnemyData[0];
        public ItemData[] items = new ItemData[0];

        [Header("Nouvelle partie")]
        [Tooltip("L'équipe de départ (les autres membres rejoignent en cours de route)")]
        public CharacterData[] startingParty = new CharacterData[0];
        public ItemCost[] startingItems = new ItemCost[0];

        [Tooltip("Version du contenu créé par le générateur (une version plus récente ajoute le nouveau contenu sans toucher au reste)")]
        public int contentVersion;

        public CharacterData FindCharacter(string id)
        {
            return Find(characters, c => c.id, id);
        }

        public EnemyData FindEnemy(string id)
        {
            return Find(enemies, e => e.id, id);
        }

        public ItemData FindItem(string id)
        {
            return Find(items, i => i.id, id);
        }

        private static T Find<T>(IEnumerable<T> list, System.Func<T, string> key, string id) where T : Object
        {
            if (list == null || string.IsNullOrEmpty(id)) return null;
            foreach (var x in list)
                if (x != null && key(x) == id) return x;
            return null;
        }
    }
}
