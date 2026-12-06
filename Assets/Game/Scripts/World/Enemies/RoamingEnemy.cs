using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniQuest.Data;
using UniQuest.UI;

namespace UniQuest.Game
{
    // Larves visibles qui errent sur la carte et chassent le joueur
    public class RoamingEnemy : MapEnemy
    {
        [SerializeField] private EnemyData[] group = new EnemyData[0];
        [Tooltip("Ids de secours si les fiches sont perdues")]
        [SerializeField] private string[] groupIds = new string[0];
        [SerializeField] private int homeRadius = 3;
        [SerializeField] private int chaseRadius = 4;
        [SerializeField] private float stepTime = 0.4f;
        [SerializeField] private Vector2 pause = new Vector2(0.5f, 1.6f);

        private static readonly Vector2Int[] Directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        private Vector2Int home;
        private Rigidbody2D body;
        private Transform player;
        private Gameplay.CombatTrigger playerShield;
        private bool moving;

        // Corps cinématique + zone de contact seulement (pas de collider solide : il ne coince jamais le joueur)
        protected override void Awake()
        {
            body = gameObject.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            var contact = gameObject.AddComponent<BoxCollider2D>();
            contact.size = new Vector2(1.6f, 1.6f);
            contact.isTrigger = true;
        }

        protected override void Start()
        {
            base.Start();
            home = Cell;
            var pc = FindFirstObjectByType<Gameplay.PlayerController>();
            if (pc != null)
            {
                player = pc.transform;
                playerShield = pc.GetComponent<Gameplay.CombatTrigger>();
            }
            ResolveGroup();
            if (spriteRenderer != null && spriteRenderer.sprite == null && group.Length > 0)
                {
                    if (group[0].mapSprite != null)
                    {
                        spriteRenderer.sprite = group[0].mapSprite;
                    }
                    else
                    {
                        spriteRenderer.sprite = group[0].battleSprite;
                    }
                }
            if (spriteRenderer == null || spriteRenderer.sprite == null) ShowPlaceholder();
            if (gameObject.activeInHierarchy) StartCoroutine(Wander());
        }

        // Pas de flottement : il marche. Contact par la distance, même sans physique
        protected override void Update()
        {
            TouchPlayer();
            if (spriteRenderer == null) return;
            float squash;
            if (moving)
            {
                squash = 1f + Mathf.Sin(Time.time * 18f) * 0.08f;
            }
            else
            {
                squash = 1f;
            }
            spriteRenderer.transform.localScale = new Vector3(baseScale.x * squash, baseScale.y / squash, 1f);
        }

        private Vector3 baseScale = Vector3.one;

        // Assez proche du joueur : combat
        private void TouchPlayer()
        {
            if (player == null || !CanEngage) return;
            if (playerShield != null && playerShield.isInvincible) return;
            if (Vector2.Distance(player.position, transform.position) > 1.05f) return;
            var carnet = Gameplay.CombatData.instance;
            if (carnet != null) carnet.Remember(player.position, transform.position);
            Engage();
        }

        // Erre, ou fonce vers le joueur s'il est proche
        private IEnumerator Wander()
        {
            if (spriteRenderer != null) baseScale = spriteRenderer.transform.localScale;
            while (true)
            {
                yield return new WaitForSeconds(Random.Range(pause.x, pause.y));
                while (!CanMove()) yield return null;

                var next = ChooseStep();
                if (next == Cell) continue;
                yield return Step(next);
            }
        }

        private bool CanMove()
        {
            return !triggered && Map != null && !UIState.BlocksGameplay && Time.timeScale > 0f &&
                   (Session == null || !Session.IsTransitioning);
        }

        // Prochaine case : vers le joueur, sinon au hasard autour de chez lui
        private Vector2Int ChooseStep()
        {
            bool playerInvincible = playerShield != null && playerShield.isInvincible;
            if (player != null && !playerInvincible)
            {
                var p = Map.WorldToCell(player.position);
                var d = p - Cell;
                if (Mathf.Abs(d.x) + Mathf.Abs(d.y) <= chaseRadius)
                {
                    // D'abord l'axe où le joueur est le plus loin, puis l'autre
                    Vector2Int horizontal = new Vector2Int(System.Math.Sign(d.x), 0);
                    Vector2Int vertical = new Vector2Int(0, System.Math.Sign(d.y));
                    Vector2Int first = vertical;
                    Vector2Int second = horizontal;
                    if (Mathf.Abs(d.x) >= Mathf.Abs(d.y))
                    {
                        first = horizontal;
                        second = vertical;
                    }
                    if (CanEnter(Cell + first, homeRadius + 2)) return Cell + first;
                    if (second != Vector2Int.zero && CanEnter(Cell + second, homeRadius + 2)) return Cell + second;
                    return Cell;
                }
            }

            var options = new List<Vector2Int>();
            foreach (var dir in Directions)
                if (CanEnter(Cell + dir, homeRadius)) options.Add(Cell + dir);
            if (options.Count == 0 || Random.value < 0.25f) return Cell;
            return options[Random.Range(0, options.Count)];
        }

        private bool CanEnter(Vector2Int cell, int radius)
        {
            if (Mathf.Abs(cell.x - home.x) + Mathf.Abs(cell.y - home.y) > radius) return false;
            if (player != null && Map.WorldToCell(player.position) == cell) return false;   // le contact suffit, pas besoin de lui marcher dessus
            return Map.IsWalkable(cell) && Map.EntityAt(cell) == null;
        }

        // Glisse d'une case à l'autre
        private IEnumerator Step(Vector2Int next)
        {
            moving = true;
            Vector3 from = transform.position;
            Vector3 to = Map.CellToWorld(next);
            MoveToCell(next);
            if (spriteRenderer != null)
            {
                spriteRenderer.sortingOrder = OverworldMap.SortingOrderFor(next);
                if (to.x != from.x) spriteRenderer.flipX = to.x > from.x;
            }
            for (float t = 0f; t < stepTime; t += Time.deltaTime)
            {
                if (triggered) break;
                body.MovePosition(Vector3.Lerp(from, to, t / stepTime));
                yield return null;
            }
            if (!triggered) body.MovePosition(to);
            moving = false;
        }

        // Le combat contre toute la meute
        public override void Engage()
        {
            if (triggered || group == null || group.Length == 0) return;
            triggered = true;
            Session.StartFight(new List<EnemyData>(group), mapEnemyId);
        }

        // Retrouve les fiches par leur id (références perdues)
        private void ResolveGroup()
        {
            GameDatabase db = null;
            if (Session != null)
            {
                db = Session.Database;
            }
            var list = new List<EnemyData>();
            if (group == null) group = new EnemyData[0];
            if (groupIds == null) groupIds = new string[0];
            int count = Mathf.Max(group.Length, groupIds.Length);
            for (int i = 0; i < count; i++)
            {
                EnemyData data = null;
                if (i < group.Length)
                {
                    data = group[i];
                }
                if (data == null && db != null && groupIds != null && i < groupIds.Length) data = db.FindEnemy(groupIds[i]);
                if (data != null) list.Add(data);
            }
            group = list.ToArray();
            if (group.Length == 0) Debug.LogWarning($"[UniQuest] Meute {mapEnemyId} : aucune fiche d'ennemi trouvée.", this);
        }

        // Sprite manquant : une tache verte, pour la voir quand même
        private void ShowPlaceholder()
        {
            Debug.LogWarning($"[UniQuest] Meute {mapEnemyId} sans sprite : relance UniQuest > 1. Générer le jeu.", this);
            if (spriteRenderer == null)
            {
                var go = new GameObject("Sprite", typeof(SpriteRenderer));
                go.transform.SetParent(transform, false);
                spriteRenderer = go.GetComponent<SpriteRenderer>();
            }
            var tex = new Texture2D(8, 8) { filterMode = FilterMode.Point };
            for (int x = 0; x < 8; x++)
                for (int y = 0; y < 8; y++)
                {
                    float dx = x - 3.5f, dy = y - 3.5f;
                    // Dans le cercle : vert, autour : transparent
                    if (dx * dx + dy * dy < 12f)
                    {
                        tex.SetPixel(x, y, new Color(0.45f, 0.75f, 0.3f));
                    }
                    else
                    {
                        tex.SetPixel(x, y, Color.clear);
                    }
                }
            tex.Apply();
            spriteRenderer.sprite = Sprite.Create(tex, new Rect(0, 0, 8, 8), new Vector2(0.5f, 0.5f), 8f);
            spriteRenderer.sortingOrder = OverworldMap.SortingOrderFor(Cell);
        }

        // Utilisé par le générateur
        public void ConfigureGroup(string id, EnemyData[] enemies, string[] ids = null)
        {
            mapEnemyId = id;
            group = enemies;
            groupIds = ids ?? new string[0];
        }
    }
}
