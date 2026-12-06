using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace UniQuest.Data
{
    [Serializable]
    public class TileRule
    {
        [Tooltip("Le caractère utilisé dans le texte de la carte (un seul caractère)")]
        public string symbol = ".";
        public string label = "Herbe";
        public Sprite sprite;
        [Tooltip("Variantes choisies selon la position (pour éviter un sol trop répétitif)")]
        public Sprite[] variants = new Sprite[0];
        [Tooltip("Optionnel : symbole du sol dessiné SOUS cette case (ex. de l'herbe sous un arbre)")]
        public string groundSymbol = "";
        public bool walkable = true;
        [Tooltip("Rencontres aléatoires possibles sur cette case (hautes herbes)")]
        public bool encounters;

        [Header("Bords (autotile)")]
        [Tooltip("16 sprites, indice = côtés qui touchent un AUTRE terrain : Nord=1, Est=2, Sud=4, Ouest=8 (ex. Nord+Ouest = 9). " +
                 "Case vide = sprite normal. Laisser vide pour un terrain sans bords.")]
        public Sprite[] edges = new Sprite[0];
        [Tooltip("Symboles considérés comme le même terrain pour les bords (en plus de ce symbole et des cases posées dessus)")]
        public string blendsWith = "";

        public bool HasEdges
        {
            get { return edges != null && edges.Length == 16; }
        }

        public Sprite EdgeSprite(int mask)
        {
            if (!HasEdges || mask <= 0 || mask > 15) return null;
            return edges[mask];
        }

        public char Symbol
        {
            get
            {
                if (string.IsNullOrEmpty(symbol))
                {
                    return ' ';
                }
                else
                {
                    return symbol[0];
                }
            }
        }

        public char Ground
        {
            get
            {
                if (string.IsNullOrEmpty(groundSymbol))
                {
                    return ' ';
                }
                else
                {
                    return groundSymbol[0];
                }
            }
        }

        public Sprite SpriteAt(int x, int y)
        {
            if (variants == null || variants.Length == 0) return sprite;
            int h = (x * 73856093) ^ (y * 19349663);
            int i = (h & 0x7FFFFFFF) % (variants.Length + 1);
            if (i == variants.Length || variants[i] == null)
            {
                return sprite;
            }
            else
            {
                return variants[i];
            }
        }
    }
}
