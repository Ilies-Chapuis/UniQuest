using System;
using UnityEngine;

namespace UniQuest.Game
{
    // Tout ce qui occupe une case de la carte
    public abstract class MapEntity : MonoBehaviour
    {
        [SerializeField] private Vector2Int cell;
        [SerializeField] private bool blocksMovement = true;
        [SerializeField] protected SpriteRenderer spriteRenderer;

        public Vector2Int Cell
        {
            get { return cell; }
        }

        public bool BlocksMovement
        {
            get { return blocksMovement; }
        }

        protected OverworldMap Map { get; private set; }
        protected GameSession Session
        {
            get { return GameSession.Instance; }
        }

        protected OverworldController World
        {
            get { return OverworldController.Instance; }
        }

        // Ajoute un collider si l'entité bloque
        protected virtual void Awake()
        {
            if (GetComponent<Collider2D>() == null && blocksMovement)
            {
                var box = gameObject.AddComponent<BoxCollider2D>();
                box.size = new Vector2(0.9f, 0.9f);
            }
        }

        protected virtual void Start()
        {
            Map = FindFirstObjectByType<OverworldMap>();
            if (Map == null) return;
            transform.position = Map.CellToWorld(cell);
            if (spriteRenderer != null) spriteRenderer.sortingOrder = OverworldMap.SortingOrderFor(cell);
            Map.Register(this);
            Refresh();
        }

        protected virtual void OnDestroy()
        {
            if (Map != null) Map.Unregister(this);
        }

        // Change de case (ennemis qui se déplacent)
        protected void MoveToCell(Vector2Int value)
        {
            if (Map != null) Map.Unregister(this);
            cell = value;
            if (Map != null) Map.Register(this);
        }

        // Applique l'état sauvegardé
        public virtual void Refresh() { }

        // Le joueur appuie sur Entrée face à cette case
        public abstract void Interact(UniQuest.Gameplay.PlayerController player);

        // Retire l'entité de la carte
        protected void Hide()
        {
            if (Map != null) Map.Unregister(this);
            gameObject.SetActive(false);
        }

        protected void Say(string speaker, string[] lines, Action done = null)
        {
            if (World != null) World.Say(speaker, lines, done);
            else done?.Invoke();
        }

        // Question Oui / Non
        protected void Ask(string question, Action yes, Action no = null)
        {
            if (OverworldController.Instance != null) OverworldController.Instance.Ask(question, yes, no);
            else yes?.Invoke();
        }

        protected void Notify(string message, Sprite icon = null)
        {
            if (World != null) World.Notify(message, icon);
        }

        // Utilisé par le générateur
        public void SetCell(Vector2Int value)
        {
            cell = value;
        }
    }
}
