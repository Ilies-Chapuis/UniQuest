using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace UniQuest.EditorTools
{
    // Range les scripts par fonctionnalité. AssetDatabase.MoveAsset garde les .meta (GUID) :
    // scènes, prefabs et fiches continuent de trouver leurs scripts.
    public static class ScriptLayout
    {
        private const string S = "Assets/Game/Scripts/";
        private const string U = "Assets/UI/Scripts/";

        // Ancien chemin -> nouveau chemin
        public static readonly string[,] Moves =
        {
            // Session : ce qui survit d'une scène à l'autre
            { S + "Runtime/GameSession.cs",                                  S + "Session/GameSession.cs" },
            { S + "Gameplay/Core/SeedManager.cs",                            S + "Session/SeedManager.cs" },
            { S + "Gameplay/Fights/MapState/CombatData.cs",                  S + "Session/CombatData.cs" },
            { S + "Gameplay/Fights/CombatResult/FightOutcome.cs",            S + "Session/FightOutcome.cs" },

            // Joueur sur la carte
            { S + "Gameplay/Overworld/PlayerController/PlayerController.cs", S + "Player/PlayerController.cs" },
            { S + "Gameplay/Overworld/PlayerController/CameraController.cs", S + "Player/CameraController.cs" },
            { S + "Runtime/Overworld/PlayerAppearance.cs",                   S + "Player/PlayerAppearance.cs" },
            { S + "Runtime/Overworld/PlayerInteraction.cs",                  S + "Player/PlayerInteraction.cs" },

            // Entrée et sortie des combats
            { S + "Gameplay/Overworld/EncounterSystem/CombatTrigger.cs",     S + "Encounters/CombatTrigger.cs" },
            { S + "Gameplay/Overworld/EncounterSystem/CombatReturn.cs",      S + "Encounters/CombatReturn.cs" },

            // La carte et ce qu'il y a dessus
            { S + "Runtime/Overworld/OverworldMap.cs",                       S + "World/OverworldMap.cs" },
            { S + "Runtime/Overworld/OverworldController.cs",                S + "World/OverworldController.cs" },
            { S + "Runtime/Overworld/MapEntity.cs",                          S + "World/Entities/MapEntity.cs" },
            { S + "Runtime/Overworld/Chest.cs",                              S + "World/Entities/Chest.cs" },
            { S + "Runtime/Overworld/NPC.cs",                                S + "World/NPCs/NPC.cs" },
            { S + "Runtime/Overworld/RecruitNPC.cs",                         S + "World/NPCs/RecruitNPC.cs" },
            { S + "Runtime/Overworld/MerchantNPC.cs",                        S + "World/NPCs/MerchantNPC.cs" },
            { S + "Runtime/Overworld/HealerNPC.cs",                          S + "World/NPCs/HealerNPC.cs" },
            { S + "Runtime/Overworld/MapEnemy.cs",                           S + "World/Enemies/MapEnemy.cs" },
            { S + "Runtime/Overworld/RoamingEnemy.cs",                       S + "World/Enemies/RoamingEnemy.cs" },

            // Le combat (scène Fight)
            { S + "Runtime/Fights/FightManager.cs",                          S + "Fight/FightManager.cs" },

            // Core : les contrats vus par l'UI
            { S + "Core/UIContracts",                                        S + "Core/Contracts" },

            // UI : les bases d'un côté, les petits composants de l'autre
            { U + "Common/MenuPanel.cs",                                      U + "Base/MenuPanel.cs" },
            { U + "Common/UIState.cs",                                        U + "Base/UIState.cs" },
            { U + "Common/UIInput.cs",                                        U + "Base/UIInput.cs" },
            { U + "Common/UINavigation.cs",                                   U + "Base/UINavigation.cs" },
            { U + "Common/UIServices.cs",                                     U + "Base/UIServices.cs" },
            { U + "Common/UITheme.cs",                                        U + "Base/UITheme.cs" },
            { U + "Common",                                                   U + "Widgets" },
            { U + "Menus/AttackRow.cs",                                       U + "Menus/Team/AttackRow.cs" },
            { U + "Menus/TeamMenu.cs",                                        U + "Menus/Team/TeamMenu.cs" },
            { U + "Menus/SaveMenu.cs",                                        U + "Menus/Saves/SaveMenu.cs" },
            { U + "Menus/SaveSlotButton.cs",                                  U + "Menus/Saves/SaveSlotButton.cs" },
            { U + "Debug",                                                    U + "FakeGame" },
        };

        // Dossiers vidés à supprimer après le rangement
        private static readonly string[] OldFolders =
        {
            S + "Gameplay", S + "Runtime",
        };

        [MenuItem("UniQuest/Ranger les scripts", priority = 40)]
        public static void Run()
        {
            if (!EditorUtility.DisplayDialog("UniQuest", "Ranger les scripts par fonctionnalité ?\n\n" +
                "Les fichiers sont déplacés avec leur .meta : rien ne se casse.\n" +
                "Pensez à committer avant, puis à pousser le résultat.", "Ranger", "Annuler")) return;

            int moved = 0;
            var errors = new List<string>();
            for (int i = 0; i < Moves.GetLength(0); i++)
            {
                string from = Moves[i, 0], to = Moves[i, 1];
                bool isFolder = AssetDatabase.IsValidFolder(from);
                if (!isFolder && !File.Exists(from)) continue;   // déjà rangé
                bool alreadyThere = File.Exists(to);
                if (isFolder)
                {
                    alreadyThere = AssetDatabase.IsValidFolder(to);
                }
                if (alreadyThere)
                {
                    continue;
                }

                EnsureFolder(Path.GetDirectoryName(to).Replace('\\', '/'));
                string error = AssetDatabase.MoveAsset(from, to);
                if (string.IsNullOrEmpty(error)) moved++;
                else errors.Add(from + " : " + error);
            }

            foreach (var folder in OldFolders) DeleteIfEmpty(folder);
            AssetDatabase.Refresh();

            foreach (var e in errors) Debug.LogError("[UniQuest] " + e);
            Debug.Log($"[UniQuest] Scripts rangés : {moved} déplacement(s).");
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        // Supprime un dossier qui ne contient plus aucun fichier
        private static void DeleteIfEmpty(string folder)
        {
            if (!AssetDatabase.IsValidFolder(folder)) return;
            foreach (var sub in AssetDatabase.GetSubFolders(folder)) DeleteIfEmpty(sub);
            if (Directory.GetFiles(folder).Length == 0 && AssetDatabase.GetSubFolders(folder).Length == 0)
                AssetDatabase.DeleteAsset(folder);
        }
    }
}
