using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UniQuest.Data;
using UniQuest.UI;
using static UniQuest.EditorTools.BuilderUtil;

namespace UniQuest.EditorTools
{
    internal static class TileRuleBuild
    {
        public static TileRule WithEdges(this TileRule rule, Sprite[] edges, string blendsWith)
        {
            rule.edges = edges;
            rule.blendsWith = blendsWith;
            return rule;
        }
    }
}
