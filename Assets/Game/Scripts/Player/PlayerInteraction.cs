using UnityEngine;
using UniQuest.Gameplay;
using UniQuest.UI;

namespace UniQuest.Game
{
    // Parler, lire, ouvrir avec Entrée
    [RequireComponent(typeof(PlayerController))]
    public class PlayerInteraction : MonoBehaviour
    {
        [SerializeField] private OverworldMap map;

        private PlayerController controller;

        private void Awake()
        {
            controller = GetComponent<PlayerController>();
        }

        private void Update()
        {
            if (map == null || !controller.CanMove) return;
            if (!UIInput.TryConsumeConfirm()) return;

            var target = FindTarget();
            if (target != null) target.Interact(controller);
        }

        // Case devant, sinon l'entité la plus proche devant le joueur
        private MapEntity FindTarget()
        {
            var target = map.EntityAt(CellInFront());
            if (target != null) return target;

            Vector2 front = (Vector2)transform.position + controller.Facing.normalized * 0.8f;
            MapEntity best = null;
            float bestDistance = float.MaxValue;
            foreach (var hit in Physics2D.OverlapCircleAll(front, 0.7f))
            {
                var e = hit.GetComponentInParent<MapEntity>();
                if (e == null || !e.isActiveAndEnabled) continue;
                float d = Vector2.Distance(front, e.transform.position);
                if (d < bestDistance) { bestDistance = d; best = e; }
            }
            return best;
        }

        // La case juste devant le joueur
        public Vector2Int CellInFront()
        {
            var cell = map.WorldToCell(transform.position);
            var f = controller.Facing;
            // Une case dans la direction où il regarde le plus
            Vector2Int step;
            if (Mathf.Abs(f.x) >= Mathf.Abs(f.y))
            {
                step = new Vector2Int(System.Math.Sign(f.x), 0);
            }
            else
            {
                step = new Vector2Int(0, System.Math.Sign(f.y));
            }
            return cell + step;
        }

        // Utilisé par le générateur
        public void Configure(OverworldMap m)
        {
            map = m;
        }
    }
}
