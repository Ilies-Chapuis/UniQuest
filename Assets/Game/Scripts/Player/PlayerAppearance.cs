using UnityEngine;
using UniQuest.Gameplay;

namespace UniQuest.Game
{
    // L'apparence de Trochu sur la carte
    [RequireComponent(typeof(PlayerController))]
    public class PlayerAppearance : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer body;
        [SerializeField] private OverworldMap map;

        [Header("Sprites selon la direction")]
        [SerializeField] private Sprite facingDown;
        [SerializeField] private Sprite facingUp;
        [SerializeField] private Sprite facingLeft;
        [SerializeField] private Sprite facingRight;

        [Header("Marche")]
        [SerializeField] private float hopHeight = 0.07f;
        [SerializeField] private float hopSpeed = 14f;

        private PlayerController controller;
        private Vector3 bodyRest;
        private float walkTime;

        private void Awake()
        {
            controller = GetComponent<PlayerController>();
            if (body != null) bodyRest = body.transform.localPosition;
        }

        private void LateUpdate()
        {
            if (body == null) return;
            Face(controller.Facing);

            if (controller.IsMoving) walkTime += Time.deltaTime;
            else walkTime = 0f;
            float hop = Mathf.Abs(Mathf.Sin(walkTime * hopSpeed)) * hopHeight;
            body.transform.localPosition = bodyRest + Vector3.up * hop;

            if (map != null) body.sortingOrder = OverworldMap.SortingOrderFor(map.WorldToCell(transform.position)) + 1;
        }

        private void Face(Vector2 dir)
        {
            Sprite s = null;
            bool flip = false;
            if (dir.y > 0.5f) s = facingUp;
            else if (dir.y < -0.5f) s = facingDown;
            else if (dir.x < -0.5f) { s = facingLeft; if (s == null) { s = facingRight; flip = true; } }
            else if (dir.x > 0.5f) s = facingRight;
            if (s == null) return;
            body.sprite = s;
            body.flipX = flip;
        }

        // Utilisé par le générateur
        public void Configure(OverworldMap m, SpriteRenderer sr, Sprite down, Sprite up, Sprite left, Sprite right)
        {
            map = m;
            body = sr;
            facingDown = down;
            facingUp = up;
            facingLeft = left;
            facingRight = right;
        }
    }
}
