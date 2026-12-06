using System.Collections.Generic;
using System;
using System.Collections;
using UnityEngine;
using UniQuest.Core;
using UniQuest.Gameplay;
using UniQuest.UI;

namespace UniQuest.Game
{
    // Gère la scène de la carte
    public class OverworldController : MonoBehaviour
    {
        public static OverworldController Instance { get; private set; }

        [SerializeField] private OverworldMap map;
        [SerializeField] private PlayerController player;
        [SerializeField] private DialogueBox dialogue;
        [SerializeField] private NotificationToast toast;
        [SerializeField] private OverworldHUD hud;
        [SerializeField] private ConfirmPopup confirm;
        [SerializeField] private ShopMenu shopMenu;
        [SerializeField] private EndingScreen ending;
        [Tooltip("Petite pause entre la détection d'une rencontre et le combat")]
        [SerializeField] private float encounterDelay = 0.35f;

        private GameSession session;
        private CombatTrigger combatTrigger;
        private SeedManagerRandom encounterRandom;
        private string currentZone;
        private Vector2Int currentCell;

        private void Awake()
        {
            Instance = this;
            session = GameSession.Instance;
            session.EnsureGame();
            combatTrigger = player.GetComponent<CombatTrigger>();
            encounterRandom = new SeedManagerRandom(SeedManager.instance);

            var state = session.State;
            if (!state.HasPosition)
            {
                state.PlayerX = map.StartCell.x;
                state.PlayerY = map.StartCell.y;
                state.FacingX = 0;
                state.FacingY = -1;
                state.HasPosition = true;
            }
            player.PlaceAt(map.CellToWorld(new Vector2Int(state.PlayerX, state.PlayerY)),
                           new Vector2(state.FacingX, state.FacingY));
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Start()
        {
            currentCell = map.WorldToCell(player.transform.position);
            UpdateZone(currentCell, forceBanner: true);
            Diagnose();

            string speaker;
            string[] lines;
            bool showEnding = session.TakeEnding();
            if (session.TakeMapDialogue(out speaker, out lines)) StartCoroutine(SayLater(speaker, lines, showEnding));
            else if (showEnding) ShowEnding();
        }

        // Résumé dans la Console : meutes et recrues présentes
        private void Diagnose()
        {
            var roamers = FindObjectsByType<RoamingEnemy>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var recruits = FindObjectsByType<RecruitNPC>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Debug.Log($"[UniQuest] Carte : {roamers.Length} meute(s), {recruits.Length} recrue(s) possible(s).");
            if (roamers.Length == 0 || recruits.Length == 0)
                Debug.LogWarning("[UniQuest] Scène Overworld ancienne : relance UniQuest > 1. Générer le jeu, puis lance depuis MainMenu.");
        }

        private IEnumerator SayLater(string speaker, string[] lines, bool thenEnding)
        {
            yield return new WaitForSeconds(0.5f);
            if (thenEnding)
            {
                Say(speaker, lines, ShowEnding);
            }
            else
            {
                Say(speaker, lines);
            }
        }

        // Écran de fin : l'équipe, son niveau, l'or
        private void ShowEnding()
        {
            if (ending == null) return;
            var sb = new System.Text.StringBuilder();
            foreach (var m in session.State.Party.PlayerMembers) sb.AppendLine($"{m.Name} — niveau {m.Level}");
            sb.AppendLine();
            sb.Append($"Or : {session.State.Inventory.Gold}");
            ending.Show(sb.ToString());
        }

        private void Update()
        {
            var cell = map.WorldToCell(player.transform.position);
            if (cell == currentCell) return;
            currentCell = cell;
            OnPlayerEnteredCell(cell, player.Facing);
        }

        private void OnPlayerEnteredCell(Vector2Int cell, Vector2 facing)
        {
            var state = session.State;
            state.PlayerX = cell.x;
            state.PlayerY = cell.y;
            state.FacingX = Mathf.RoundToInt(facing.x);
            state.FacingY = Mathf.RoundToInt(facing.y);

            UpdateZone(cell, forceBanner: false);
            CheckEncounter(cell);
        }

        private void UpdateZone(Vector2Int cell, bool forceBanner)
        {
            string zone = map.ZoneNameAt(cell);
            session.State.ZoneName = zone;
            if (zone == currentZone && !forceBanner) return;
            currentZone = zone;
            if (hud != null) hud.ShowZone(zone);
        }

        // Rencontre aléatoire dans les hautes herbes
        private void CheckEncounter(Vector2Int cell)
        {
            if (!player.CanMove) return;
            if (combatTrigger != null && combatTrigger.isInvincible) return;

            var table = map.EncounterTableAt(cell);
            if (table == null) return;

            var state = session.State;
            state.StepsSinceEncounter++;
            if (state.StepsSinceEncounter < table.minStepsBetween) return;
            if (!encounterRandom.Chance(table.chancePerStep)) return;

            var group = table.PickGroup(encounterRandom);
            if (group.Count > 0) StartCoroutine(Encounter(group));
        }

        private IEnumerator Encounter(List<Data.EnemyData> group)
        {
            player.Frozen = true;
            var carnet = CombatData.instance;
            if (carnet != null) carnet.Remember(player.transform.position, new Vector2(-9999f, -9999f));
            Notify("!");
            yield return new WaitForSeconds(encounterDelay);
            session.StartFight(group);
        }

        public void Say(string speaker, string[] lines, Action done = null)
        {
            if (dialogue == null || lines == null || lines.Length == 0) { done?.Invoke(); return; }
            dialogue.Show(speaker, lines, done);
        }

        // Question Oui / Non
        public void Ask(string question, Action yes, Action no = null)
        {
            if (confirm == null) { yes?.Invoke(); return; }
            StartCoroutine(AskLater(question, yes, no));
        }

        private IEnumerator AskLater(string question, Action yes, Action no)
        {
            UIState.Push();
            yield return new WaitForSecondsRealtime(0.3f);
            UIState.Pop();
            confirm.Ask(question, yes, no, defaultYes: true);
        }

        // Ouvre la boutique d'un marchand
        public void OpenShop(Contracts.IShop shop)
        {
            if (shopMenu != null) shopMenu.Show(shop);
        }

        public void Notify(string message, Sprite icon = null)
        {
            if (toast != null) toast.Show(message, icon);
        }

        // Utilisé par le générateur
        public void Configure(OverworldMap m, PlayerController p, DialogueBox d, NotificationToast t, OverworldHUD h, ConfirmPopup c, ShopMenu s)
        {
            confirm = c;
            shopMenu = s;
            map = m;
            player = p;
            dialogue = d;
            toast = t;
            hud = h;
        }
    }
}
