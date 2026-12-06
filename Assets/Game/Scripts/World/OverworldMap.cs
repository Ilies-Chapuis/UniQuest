using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UniQuest.Core;
using UniQuest.Data;

namespace UniQuest.Game
{
    // La carte du monde
    public class OverworldMap : MonoBehaviour
    {
        [TextArea(12, 50)]
        [SerializeField] private string layoutText = "";
        [SerializeField] private TilePalette palette;
        [SerializeField] private MapZone[] zones = new MapZone[0];
        [SerializeField] private string defaultZoneName = "Village";
        [Tooltip("Case de départ d'une nouvelle partie")]
        [SerializeField] private Vector2Int startCell;
        [Tooltip("Coché : la carte vient des Tilemaps peintes à la main, le générateur ne la repeint plus")]
        [SerializeField] private bool paintedByHand;
        [Tooltip("Ancienne version de la carte (un SpriteRenderer par case) : retirée à la reconstruction")]
        [SerializeField, HideInInspector] private Transform tilesRoot;

        private MapLayout layout;
        private readonly Dictionary<Vector2Int, MapEntity> entities = new Dictionary<Vector2Int, MapEntity>();

        public MapLayout Layout
        {
            get { return layout ?? (layout = MapLayout.Parse(layoutText)); }
        }

        public Vector2Int StartCell
        {
            get { return startCell; }
        }

        public int Width
        {
            get { return Layout.Width; }
        }

        public int Height
        {
            get { return Layout.Height; }
        }

        // Les cases de collision restent invisibles en jeu
        private void Awake()
        {
            var collisions = transform.Find(GridName + "/Collisions");
            TilemapRenderer r = null;
            if (collisions != null)
            {
                r = collisions.GetComponent<TilemapRenderer>();
            }
            if (r != null) r.enabled = false;
        }

        public bool PaintedByHand { get { return paintedByHand; } set { paintedByHand = value; } }

        public bool IsWalkable(Vector2Int cell)
        {
            if (!Layout.InBounds(cell.x, cell.y)) return false;
            // Carte peinte : les cases de collision bloquent. Carte en texte : la règle de la palette
            if (paintedByHand)
            {
                if (HasTile("Collisions", cell))
                {
                    return false;
                }
            }
            else
            {
                if (!palette.IsWalkable(Layout.Get(cell.x, cell.y)))
                {
                    return false;
                }
            }
            var e = EntityAt(cell);
            return e == null || !e.BlocksMovement;
        }

        public MapEntity EntityAt(Vector2Int cell)
        {
            MapEntity e;
            if (entities.TryGetValue(cell, out e) && e != null && e.isActiveAndEnabled)
            {
                return e;
            }
            else
            {
                return null;
            }
        }

        public MapZone ZoneAt(Vector2Int cell)
        {
            foreach (var z in zones)
                if (z != null && z.area.Contains(cell)) return z;
            return null;
        }

        public string ZoneNameAt(Vector2Int cell)
        {
            var z = ZoneAt(cell);
            if (z != null)
            {
                return z.name;
            }
            else
            {
                return defaultZoneName;
            }
        }

        // La table de rencontres si la case en déclenche
        public EncounterTable EncounterTableAt(Vector2Int cell)
        {
            bool grass;
            if (paintedByHand)
            {
                grass = PaintedEncounters(cell);
            }
            else
            {
                grass = palette.HasEncounters(Layout.Get(cell.x, cell.y));
            }
            if (!grass) return null;
            var z = ZoneAt(cell);
            if (z != null)
            {
                return z.encounters;
            }
            else
            {
                return null;
            }
        }

        public Vector3 CellToWorld(Vector2Int cell)
        {
            return transform.position + new Vector3(cell.x + 0.5f, cell.y + 0.5f, 0f);
        }

        public Vector2Int WorldToCell(Vector3 world)
        {
            var local = world - transform.position;
            return new Vector2Int(Mathf.FloorToInt(local.x), Mathf.FloorToInt(local.y));
        }

        // Ordre d'affichage selon la ligne
        public static int SortingOrderFor(Vector2Int cell)
        {
            return 1000 - cell.y * 10;
        }

        public TilePalette Palette { get { return palette; } set { palette = value; } }

        public void Register(MapEntity e)
        {
            entities[e.Cell] = e;
        }

        public void Unregister(MapEntity e)
        {
            MapEntity current;
            if (entities.TryGetValue(e.Cell, out current) && current == e) entities.Remove(e.Cell);
        }

        // Carte peinte : lecture des Tilemaps
        private readonly Dictionary<string, Tilemap> tilemaps = new Dictionary<string, Tilemap>();
        private HashSet<Sprite> encounterSprites;

        private Tilemap TilemapNamed(string name)
        {
            Tilemap map;
            if (tilemaps.TryGetValue(name, out map) && map != null) return map;
            var t = transform.Find(GridName + "/" + name);
            if (t != null)
            {
                map = t.GetComponent<Tilemap>();
            }
            else
            {
                map = null;
            }
            tilemaps[name] = map;
            return map;
        }

        private bool HasTile(string tilemap, Vector2Int cell)
        {
            var map = TilemapNamed(tilemap);
            return map != null && map.HasTile(new Vector3Int(cell.x, cell.y, 0));
        }

        // Hautes herbes, roseaux, pustules : reconnus à leur sprite
        private bool PaintedEncounters(Vector2Int cell)
        {
            if (encounterSprites == null)
            {
                encounterSprites = new HashSet<Sprite>();
                foreach (var r in palette.rules)
                {
                    if (r == null || !r.encounters) continue;
                    if (r.sprite != null) encounterSprites.Add(r.sprite);
                    if (r.variants != null) foreach (var v in r.variants) if (v != null) encounterSprites.Add(v);
                }
            }
            var pos = new Vector3Int(cell.x, cell.y, 0);
            foreach (var name in new[] { "Décor", "Sol" })
            {
                var map = TilemapNamed(name);
                if (map != null && encounterSprites.Contains(map.GetSprite(pos))) return true;
            }
            return false;
        }

        // Peint la carte dans les Tilemaps
        [ContextMenu("Reconstruire les tuiles")]
        public void BuildVisuals()
        {
            if (paintedByHand)
            {
                Debug.LogWarning("[UniQuest] Carte peinte à la main : décoche « Painted By Hand » pour la repeindre depuis le texte.", this);
                return;
            }
            layout = MapLayout.Parse(layoutText);
            if (palette == null || palette.rules == null || palette.rules.Length == 0)
            {
                Debug.LogError("[UniQuest] OverworldMap : aucune palette de tuiles assignée (champ Palette vide). " +
                               "Relance UniQuest > 1. Générer le jeu.", this);
                return;
            }

            if (tilesRoot != null) { DestroyImmediate(tilesRoot.gameObject); tilesRoot = null; }
            var oldBoxes = transform.Find("Collisions");
            if (oldBoxes != null) DestroyImmediate(oldBoxes.gameObject);

            var grid = transform.Find(GridName);
            if (grid != null) DestroyImmediate(grid.gameObject);
            var gridGo = new GameObject(GridName);
            gridGo.transform.SetParent(transform, false);
            gridGo.AddComponent<Grid>().cellSize = new Vector3(1f, 1f, 0f);

            under = NewTilemap(gridGo.transform, "Sol - dessous", -25);
            ground = NewTilemap(gridGo.transform, "Sol", -20);
            decor = NewTilemap(gridGo.transform, "Décor", -10);
            missing = 0;

            for (int y = 0; y < layout.Height; y++)
                for (int x = 0; x < layout.Width; x++)
                {
                    var rule = palette.Get(layout.Get(x, y));
                    if (rule == null) continue;

                    TileRule groundRule = null;
                    if (rule.Ground != ' ')
                    {
                        groundRule = palette.Get(rule.Ground);
                    }
                    if (groundRule != null)
                    {
                        PaintTerrain(groundRule, x, y, ground, under);
                        PaintTerrain(rule, x, y, decor, under);
                    }
                    else PaintTerrain(rule, x, y, ground, under);
                }

            BuildCollisions(gridGo.transform);

            if (missing > 0)
                Debug.LogWarning($"[UniQuest] {missing} case(s) sans tuile Unity : relance UniQuest > 1. Générer le jeu " +
                                 "pour créer les assets Tile de la palette.", this);
        }

        private const string GridName = "Grille";
        private Tilemap under, ground, decor;
        private int missing;

        private static Tilemap NewTilemap(Transform grid, string name, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(grid, false);
            var map = go.AddComponent<Tilemap>();
            var renderer = go.AddComponent<TilemapRenderer>();
            renderer.sortingOrder = order;
            return map;
        }

        // Tilemap de collisions
        private void BuildCollisions(Transform grid)
        {
            var tile = palette.collisionTile;
            if (tile == null)
            {
                Debug.LogError("[UniQuest] La palette n'a pas de tuile de collision : relance UniQuest > 1. Générer le jeu.", this);
                return;
            }

            var go = new GameObject("Collisions");
            go.transform.SetParent(grid, false);
            var map = go.AddComponent<Tilemap>();
            var renderer = go.AddComponent<TilemapRenderer>();
            renderer.enabled = false;

            for (int y = -1; y <= layout.Height; y++)
                for (int x = -1; x <= layout.Width; x++)
                {
                    bool border = x < 0 || y < 0 || x >= layout.Width || y >= layout.Height;
                    if (border || !palette.IsWalkable(layout.Get(x, y)))
                        map.SetTile(new Vector3Int(x, y, 0), tile);
                }

            var body = go.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Static;
            var tilemapCollider = go.AddComponent<TilemapCollider2D>();
            var composite = go.AddComponent<CompositeCollider2D>();
            composite.geometryType = CompositeCollider2D.GeometryType.Polygons;
            tilemapCollider.compositeOperation = Collider2D.CompositeOperation.Merge;
        }

        private static readonly Vector2Int[] Sides = { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };

        // Peint une case, avec ses bords
        private void PaintTerrain(TileRule rule, int x, int y, Tilemap target, Tilemap below)
        {
            int mask = 0;
            TileRule other = null;
            if (rule.HasEdges)
            {
                for (int i = 0; i < 4; i++)
                {
                    var n = new Vector2Int(x, y) + Sides[i];
                    if (!layout.InBounds(n.x, n.y)) continue;
                    var nr = palette.Get(layout.Get(n.x, n.y));
                    if (nr == null || SameTerrain(rule, nr)) continue;
                    mask |= 1 << i;
                    if (other == null) {
                        if (nr.Ground != ' ')
                        {
                            other = palette.Get(nr.Ground) ?? nr;
                        }
                        else
                        {
                            other = nr;
                        }
                    }
                }
            }

            var edged = rule.EdgeSprite(mask);
            if (edged == null)
            {
                Paint(target, rule.SpriteAt(x, y), x, y);
                return;
            }
            if (other != null) Paint(below, other.SpriteAt(x, y), x, y);
            Paint(target, edged, x, y);
        }

        private static bool SameTerrain(TileRule rule, TileRule neighbour)
        {
            if (neighbour.Symbol == rule.Symbol || neighbour.Ground == rule.Symbol) return true;
            return !string.IsNullOrEmpty(rule.blendsWith) && rule.blendsWith.IndexOf(neighbour.Symbol) >= 0;
        }

        private void Paint(Tilemap map, Sprite sprite, int x, int y)
        {
            if (sprite == null) return;
            var tile = palette.TileFor(sprite);
            if (tile == null) { missing++; return; }
            map.SetTile(new Vector3Int(x, y, 0), tile);
        }

#if UNITY_EDITOR
        // Les zones dessinées dans la vue Scene
        private void OnDrawGizmosSelected()
        {
            foreach (var z in zones)
            {
                if (z == null) continue;
                if (z.encounters != null)
                {
                    Gizmos.color = new Color(1f, 0.3f, 0.3f, 0.6f);
                }
                else
                {
                    Gizmos.color = new Color(0.3f, 1f, 0.5f, 0.6f);
                }
                var center = transform.position + new Vector3(z.area.x + z.area.width / 2f, z.area.y + z.area.height / 2f, 0f);
                Gizmos.DrawWireCube(center, new Vector3(z.area.width, z.area.height, 0f));
            }
        }
#endif
    }
}
