using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace UniQuest.Data
{
    // Caractère de la carte → tuile
    [CreateAssetMenu(menuName = "UniQuest/Palette de tuiles", fileName = "TilePalette")]
    public class TilePalette : ScriptableObject
    {
        [Tooltip("Taille d'une case en pixels (doit correspondre aux sprites)")]
        public int tileSize = 16;
        [Tooltip("Version du générateur qui a créé la palette (une version plus récente la refait)")]
        public int version;
        public TileRule[] rules = new TileRule[0];

        [Header("Tilemap Unity")]
        [Tooltip("Les tuiles (assets Tile) de chaque sprite utilisé : c'est ce que la Tilemap peint. Remplies par le générateur.")]
        public Tile[] tiles = new Tile[0];
        [Tooltip("Tuile invisible peinte sur la Tilemap \"Collisions\" (cases où l'on ne marche pas)")]
        public Tile collisionTile;

        [NonSerialized] private Dictionary<Sprite, Tile> bySprite;

        // La tuile Unity qui affiche ce sprite
        public Tile TileFor(Sprite sprite)
        {
            if (sprite == null || tiles == null) return null;
            if (bySprite == null)
            {
                bySprite = new Dictionary<Sprite, Tile>();
                foreach (var t in tiles)
                    if (t != null && t.sprite != null && !bySprite.ContainsKey(t.sprite)) bySprite.Add(t.sprite, t);
            }
            Tile tile;
            if (bySprite.TryGetValue(sprite, out tile))
            {
                return tile;
            }
            else
            {
                return null;
            }
        }

        // Vide le cache après une modif
        private void OnValidate()
        {
            bySprite = null;
        }

        public TileRule Get(char symbol)
        {
            foreach (var r in rules)
                if (r != null && r.Symbol == symbol) return r;
            return null;
        }

        public bool IsWalkable(char symbol)
        {
            var r = Get(symbol);
            return r != null && r.walkable;
        }

        public bool HasEncounters(char symbol)
        {
            var r = Get(symbol);
            return r != null && r.encounters;
        }
    }
}
