// Gameplay : Guillaume ([Intégration] = modifié pour le projet)

using UnityEngine;

namespace UniQuest.Gameplay
{
    public class CombatReturn : MonoBehaviour
    {
        // [Intégration] Distance max pour retrouver l'ennemi
        private const float SamePlace = 0.75f;

        // [Intégration] Petite invincibilité après une victoire
        public float invincibleAfterVictory = 1f;

        // Appelée une seule fois au chargement de la carte.
        // Called only once when the map loads.
        void Start()
        {
            CombatData carnet = CombatData.instance;

            // [Intégration] Pas de carnet, ou pas de combat à traiter
            if (carnet == null || carnet.fightResult == FightOutcome.None)
            {
                return;
            }

            // Déplace le joueur aux coordonnées enregistrées
            // dans le carnet lorsque le joueur revient sur la carte.
            // Moves the player to the coordinates saved
            // in the notebook when the player returns to the map.
            if (carnet.hasPosition)
            {
                PlayerController player = GetComponent<PlayerController>();
                if (player != null)
                {
                    player.PlaceAt(carnet.positionPlayer, Vector2.zero);
                }
                else
                {
                    transform.position = carnet.positionPlayer;
                }
            }

            CombatTrigger combatTrigger = GetComponent<CombatTrigger>();

            // Si le combat s'est terminé par une victoire.
            // If the fight ended in a victory.
            if (carnet.fightResult == FightOutcome.Victory)
            {
                // Victoire du joueur : on retire l'ennemi de la map.
                // Rassemble tous les ennemis de la scène dans un tableau de GameObject.
                // Player victory: we remove the enemy from the map.
                // Gathers all the enemies of the scene in a GameObject array.
                GameObject[] enemies = GameObject.FindGameObjectsWithTag(CombatTrigger.EnemyTag);

                // Affiche combien d'ennemis sont trouvés dans le tableau de la scène.
                // Displays how many enemies were found in the scene's array.
                Debug.Log("Ennemis trouvés : " + enemies.Length);

                // Pour chaque ennemi présent dans le tableau enemies.
                // For each enemy in the enemies array.
                foreach (GameObject enemy in enemies)
                {
                    // Si la position de cet ennemi est celle notée dans le carnet : c'est l'ennemi battu.
                    // If this enemy's position is the one saved in the notebook: it is the defeated enemy.
                    if (Vector2.Distance(enemy.transform.position, carnet.positionEnemy) < SamePlace)
                    {
                        // [Intégration] Désactivé tout de suite
                        enemy.SetActive(false);
                    }
                }

                if (combatTrigger != null)
                {
                    combatTrigger.StartInvincibility(invincibleAfterVictory);
                }
            }

            // Si le résultat d'un combat est escape par le joueur lors d'un combat.
            // If the result of a fight is an escape by the player during a fight.
            if (carnet.fightResult == FightOutcome.Escape)
            {
                // On active l'invincibilité.
                // Activate invincibility.
                if (combatTrigger != null)
                {
                    combatTrigger.StartInvincibility();
                }
            }

            // On remet le résultat à zéro : le combat a été traité
            // We reset the result to zero: the fight has been handled.
            carnet.Clear();
        }
    }
}
