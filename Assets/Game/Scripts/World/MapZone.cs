using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UniQuest.Core;
using UniQuest.Data;

namespace UniQuest.Game
{
    // Une zone de la carte
    [Serializable]
    public class MapZone
    {
        public string name = "Zone";
        [Tooltip("Cases couvertes (x, y = coin en bas à gauche)")]
        public RectInt area;
        [Tooltip("Rencontres dans les hautes herbes de cette zone (vide = aucune)")]
        public EncounterTable encounters;
    }
}
