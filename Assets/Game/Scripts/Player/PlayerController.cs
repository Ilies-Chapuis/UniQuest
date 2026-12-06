// Gameplay : Guillaume ([Intégration] = modifié pour le projet)

using UnityEngine;
using UnityEngine.InputSystem;
using UniQuest.Game;
using UniQuest.UI;

namespace UniQuest.Gameplay
{
    public class PlayerController : MonoBehaviour
    {
        // Boîte vide pour l'instant : elle contiendra le RigidBody2D du joueur.
        private Rigidbody2D rb;

        // Vitesse du joueur
        public float speed = 5f;

        // Boîte qui retient la direction voulue (x, y)
        private Vector2 direction;

        // [Intégration] Dernière direction prise
        private Vector2 facing = new Vector2(0, -1);

        // [Intégration] Bloqué de l'extérieur
        public bool Frozen { get; set; }

        // [Intégration] Lecture seule pour les autres scripts
        public Vector2 Direction { get { return direction; } }
        public Vector2 Facing { get { return facing; } }
        public bool IsMoving { get { return direction != Vector2.zero; } }

        // [Intégration] Le joueur peut-il bouger maintenant ?
        public bool CanMove
        {
            get
            {
                return !Frozen && !UIState.BlocksGameplay && Time.timeScale > 0f &&
                       (GameSession.Instance == null || !GameSession.Instance.IsTransitioning);
            }
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            // On remplit la boîte avec le Rigidbody2D qui est sur le Player
            rb = GetComponent<Rigidbody2D>();

        }

        // Update is called once per frame
        void Update()
        {
            direction = new Vector2 (0, 0);

            // [Intégration] Pas de clavier, ou le jeu ne laisse pas bouger
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || !CanMove)
            {
                return;
            }

            // Si la flèche droite est enfoncée en ce moment
            if (keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed)
            {
                direction = new Vector2 (1, 0);
            }

            // Si la flèche gauche est enfoncée en ce moment
            // [Intégration] Q sur un clavier AZERTY = touche "a" pour Unity
            if (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed)
            {
                direction = new Vector2 (-1, 0);
            }

            // Si la flèche du bas est enfoncée en ce moment
            if (keyboard.downArrowKey.isPressed || keyboard.sKey.isPressed)
            {
                direction = new Vector2 (0, -1);
            }

            // Si la flèche du haut est enfoncée en ce moment
            // [Intégration] Z sur un clavier AZERTY = touche "w" pour Unity
            if (keyboard.upArrowKey.isPressed || keyboard.wKey.isPressed)
            {
                direction = new Vector2 (0, 1);
            }

            // [Intégration] On retient la dernière direction prise
            if (direction != Vector2.zero)
            {
                facing = direction;
            }
        }

        // FixedUpdate est appelée à rythme fixe (50 fois par seconde), comme la physique d'Unity.
        // On y applique le mouvement au Rigidbody2D, pour que la vitesse soit la même sur tous les PC.
        void FixedUpdate()
        {
            // La vitesse devient : direction x vitesse (on remplace l'ancienne vitesse)
            rb.linearVelocity = direction * speed;
        }

        // [Intégration] Place le joueur
        public void PlaceAt(Vector2 position, Vector2 lookAt)
        {
            transform.position = position;
            if (lookAt != Vector2.zero) facing = lookAt;
            if (rb == null) rb = GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.position = position;
                rb.linearVelocity = Vector2.zero;
            }
        }
    }
}
