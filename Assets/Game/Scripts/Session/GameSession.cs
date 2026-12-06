using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UniQuest.Contracts;
using UniQuest.Core;
using UniQuest.Data;
using UniQuest.UI;

namespace UniQuest.Game
{
    // Le chef d'orchestre du jeu
    [DefaultExecutionOrder(-1000)]
    public class GameSession : MonoBehaviour, IParty, IInventory, ISaveService
    {
        public const string DatabaseResourcePath = "UniQuest/GameDatabase";
        private const string LastSlotKey = "UniQuest.LastSlot";
        private const int Slots = 3;

        public static GameSession Instance { get; private set; }

        // Crée la session au lancement
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            if (Instance != null) return;
            var go = new GameObject("GameSession");
            go.AddComponent<GameSession>();

            var gameplay = new GameObject("Gameplay (CombatData + SeedManager)");
            gameplay.AddComponent<Gameplay.CombatData>();
            gameplay.AddComponent<Gameplay.SeedManager>();
        }

        public GameDatabase Database { get; private set; }
        public GameState State { get; private set; }
        public bool HasGame
        {
            get { return State != null; }
        }

        public bool IsTransitioning { get; private set; }

        public PendingEncounter PendingEncounter { get; private set; }
        private string pendingSpeaker;
        private string[] pendingLines;
        private bool pendingEnding;

        private CanvasGroup fader;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            Database = Resources.Load<GameDatabase>(DatabaseResourcePath);
            if (Database == null)
            {
                Debug.LogWarning("[UniQuest] GameDatabase introuvable dans Resources/UniQuest. " +
                                 "Lance le menu UniQuest > 1. Générer le jeu. En attendant, contenu par défaut sans sprites.");
                Database = DefaultContent.Build().Database;
            }

            BuildFader();
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                SceneManager.sceneLoaded -= HandleSceneLoaded;
                Instance = null;
            }
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Time.timeScale = 1f;
            UIState.Reset();
            if (scene.name == SceneNames.MainMenu) SetState(null);
        }

        private void Update()
        {
            if (HasGame && !IsTransitioning) State.PlayTimeSeconds += Time.deltaTime;
            CheckCheats();
        }

        // F9 : toute l'équipe au niveau 99. F10 : invulnérabilité oui / non
        private void CheckCheats()
        {
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard == null || !HasGame)
            {
                return;
            }

            if (keyboard.f9Key.wasPressedThisFrame)
            {
                foreach (var member in State.Party.PlayerMembers)
                {
                    member.CheatMaxLevel();
                }
                RaisePartyChanged();
                ShowCheatMessage("Triche : toute l'équipe passe au niveau 99 !");
            }

            if (keyboard.f10Key.wasPressedThisFrame)
            {
                Cheats.Invulnerable = !Cheats.Invulnerable;
                if (Cheats.Invulnerable)
                {
                    ShowCheatMessage("Triche : invulnérabilité ACTIVÉE");
                }
                else
                {
                    ShowCheatMessage("Triche : invulnérabilité désactivée");
                }
            }
        }

        private void ShowCheatMessage(string message)
        {
            Debug.Log("[UniQuest] " + message);
            var toast = FindFirstObjectByType<NotificationToast>();
            if (toast != null)
            {
                toast.Show(message);
            }
        }

        public void NewGame(int? seed)
        {
            SetState(GameState.NewGame(Database, seed ?? SeededRandom.NewSeed()));
            Debug.Log($"[UniQuest] Nouvelle partie, seed = {State.Seed}");
        }

        // Garantit qu'une partie existe
        public void EnsureGame()
        {
            if (!HasGame) NewGame(MainMenu.RequestedSeed);
        }

        private void SetState(GameState next)
        {
            if (State != null)
            {
                State.Party.OnPartyChanged -= RaisePartyChanged;
                State.Inventory.OnInventoryChanged -= RaiseInventoryChanged;
            }
            State = next;
            PendingEncounter = null;
            pendingLines = null;
            pendingEnding = false;

            if (Gameplay.CombatData.instance != null) Gameplay.CombatData.instance.Clear();
            if (State != null && Gameplay.SeedManager.instance != null)
                Gameplay.SeedManager.instance.UseSeed(State.Seed, State.EncounterDraws);
            if (State != null)
            {
                State.Party.OnPartyChanged += RaisePartyChanged;
                State.Inventory.OnInventoryChanged += RaiseInventoryChanged;
            }
            RaisePartyChanged();
            RaiseInventoryChanged();
        }

        // Lance un combat contre un groupe
        public void StartFight(List<EnemyData> group, string mapEnemyId = null, string speaker = null,
                               string[] victoryLines = null, bool isFinal = false)
        {
            if (group == null || group.Count == 0 || IsTransitioning) return;
            StartFight(group[0], mapEnemyId, speaker, victoryLines, isFinal);
            if (PendingEncounter != null) PendingEncounter.Group = new List<EnemyData>(group);
        }

        // Lance un combat
        public void StartFight(EnemyData enemy, string mapEnemyId = null, string speaker = null, string[] victoryLines = null, bool isFinal = false)
        {
            if (enemy == null || IsTransitioning) return;
            PendingEncounter = new PendingEncounter
            {
                Enemy = enemy,
                MapEnemyId = mapEnemyId,
                Speaker = speaker,
                VictoryLines = victoryLines,
                IsFinal = isFinal,
            };
            State.StepsSinceEncounter = 0;
            LoadScene(SceneNames.Fight, 0.25f);
        }

        // Le FightManager récupère le combat à jouer
        public PendingEncounter TakeEncounter()
        {
            var e = PendingEncounter;
            PendingEncounter = null;
            return e;
        }

        // Fin d'un combat gagné ou fui
        public void EndFight(FightOutcome outcome, PendingEncounter encounter)
        {
            var carnet = Gameplay.CombatData.instance;
            if (carnet != null)
                {
                    if (outcome.PlayerWon)
                    {
                        carnet.fightResult = Gameplay.FightOutcome.Victory;
                    }
                    else
                    {
                        if (outcome.PlayerFled)
                        {
                            carnet.fightResult = Gameplay.FightOutcome.Escape;
                        }
                        else
                        {
                            carnet.fightResult = Gameplay.FightOutcome.Defeat;
                        }
                    }
                }

            if (outcome.PlayerWon && encounter != null)
            {
                if (!string.IsNullOrEmpty(encounter.MapEnemyId)) State.MarkMapEnemyDefeated(encounter.MapEnemyId);
                if (encounter.IsFinal) pendingEnding = true;
                if (encounter.VictoryLines != null && encounter.VictoryLines.Length > 0)
                {
                    pendingSpeaker = encounter.Speaker;
                    pendingLines = encounter.VictoryLines;
                }
            }
            LoadScene(SceneNames.Overworld);
        }

        // Le boss final vient d'être battu : la carte affiche la fin
        public bool TakeEnding()
        {
            bool ending = pendingEnding;
            pendingEnding = false;
            return ending;
        }

        // Texte à afficher en revenant sur la carte
        public bool TakeMapDialogue(out string speaker, out string[] lines)
        {
            speaker = pendingSpeaker;
            lines = pendingLines;
            pendingSpeaker = null;
            pendingLines = null;
            return lines != null;
        }

        public void LoadScene(string sceneName, float fadeTime = 0.35f)
        {
            if (IsTransitioning) return;
            StartCoroutine(FadeAndLoad(sceneName, fadeTime));
        }

        private IEnumerator FadeAndLoad(string sceneName, float fadeTime)
        {
            IsTransitioning = true;
            fader.blocksRaycasts = true;
            yield return Fade(0f, 1f, fadeTime);

            MenuPanel.CloseAll();
            var op = SceneManager.LoadSceneAsync(sceneName);
            while (!op.isDone) yield return null;

            yield return Fade(1f, 0f, fadeTime);
            fader.blocksRaycasts = false;
            IsTransitioning = false;
        }

        private IEnumerator Fade(float from, float to, float duration)
        {
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                fader.alpha = Mathf.Lerp(from, to, t / duration);
                yield return null;
            }
            fader.alpha = to;
        }

        // Un écran noir plein écran, au-dessus de tout
        private void BuildFader()
        {
            var canvasGo = new GameObject("Fader", typeof(RectTransform), typeof(Canvas), typeof(CanvasGroup));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000;
            fader = canvasGo.GetComponent<CanvasGroup>();
            fader.alpha = 0f;
            fader.blocksRaycasts = false;
            fader.interactable = false;

            var black = new GameObject("Black", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            black.transform.SetParent(canvasGo.transform, false);
            black.GetComponent<Image>().color = new Color32(0x0C, 0x06, 0x0E, 0xFF);
            var rect = black.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static readonly List<ICombatant> NoMembers = new List<ICombatant>();
        private static readonly List<IItemInfo> NoItems = new List<IItemInfo>();

        public IReadOnlyList<ICombatant> Members
        {
            get
            {
                if (HasGame)
                {
                    return State.Party.Members;
                }
                else
                {
                    return NoMembers;
                }
            }
        }

        public event Action OnPartyChanged;
        private void RaisePartyChanged()
        {
            OnPartyChanged?.Invoke();
        }

        public IReadOnlyList<IItemInfo> Items
        {
            get
            {
                if (HasGame)
                {
                    return State.Inventory.Items;
                }
                else
                {
                    return NoItems;
                }
            }
        }

        public int Gold
        {
            get
            {
                if (HasGame)
                {
                    return State.Inventory.Gold;
                }
                else
                {
                    return 0;
                }
            }
        }

        public event Action OnInventoryChanged;
        private void RaiseInventoryChanged()
        {
            OnInventoryChanged?.Invoke();
        }

        public bool Use(IItemInfo item, ICombatant target)
        {
            if (!HasGame) return false;
            bool ok = State.Inventory.Use(item, target);
            if (ok) State.Party.NotifyChanged();
            return ok;
        }

        public void Discard(IItemInfo item) { if (HasGame) State.Inventory.Discard(item); }
        public bool CanUpgradeWeapon(ICombatant owner)
        {
            return HasGame && State.Inventory.CanUpgradeWeapon(owner);
        }

        public string GetUpgradeCost(ICombatant owner)
        {
            if (HasGame)
            {
                return State.Inventory.GetUpgradeCost(owner);
            }
            else
            {
                return "";
            }
        }

        public bool UpgradeWeapon(ICombatant owner)
        {
            if (!HasGame) return false;
            bool ok = State.Inventory.UpgradeWeapon(owner);
            if (ok) State.Party.NotifyChanged();
            return ok;
        }

        public int SlotCount
        {
            get { return Slots; }
        }

        private static string SlotPath(int index)
        {
            return Path.Combine(Application.persistentDataPath, $"uniquest_save_{index + 1}.json");
        }

        private static SaveData ReadSlot(int index)
        {
            try
            {
                string path = SlotPath(index);
                if (!File.Exists(path)) return null;
                return JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[UniQuest] Sauvegarde {index + 1} illisible : {e.Message}");
                return null;
            }
        }

        public IReadOnlyList<SaveSlotInfo> GetSlots()
        {
            var list = new List<SaveSlotInfo>();
            for (int i = 0; i < Slots; i++)
            {
                var data = ReadSlot(i);
                if (data == null)
                {
                    list.Add(new SaveSlotInfo { Index = i, IsEmpty = true });
                    continue;
                }
                DateTime savedAt;
                DateTime.TryParse(data.savedAtIso, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out savedAt);
                string zoneName = data.zoneName;
                if (string.IsNullOrEmpty(zoneName))
                {
                    zoneName = "?";
                }
                list.Add(new SaveSlotInfo
                {
                    Index = i,
                    IsEmpty = false,
                    ZoneName = zoneName,
                    SavedAt = savedAt,
                    PlayTime = TimeSpan.FromSeconds(data.playTimeSeconds),
                    Seed = data.seed,
                    PartySummary = GameState.PartySummary(data),
                });
            }
            return list;
        }

        public bool HasAnySave
        {
            get
            {
                for (int i = 0; i < Slots; i++) if (File.Exists(SlotPath(i))) return true;
                return false;
            }
        }

        public int LastUsedSlot
        {
            get
            {
                int slot = PlayerPrefs.GetInt(LastSlotKey, -1);
                if (slot >= 0 && slot < Slots && File.Exists(SlotPath(slot)))
                {
                    return slot;
                }
                else
                {
                    return -1;
                }
            }
        }

        public bool Save(int slotIndex)
        {
            if (!HasGame || slotIndex < 0 || slotIndex >= Slots) return false;
            try
            {
                if (Gameplay.SeedManager.instance != null) State.EncounterDraws = Gameplay.SeedManager.instance.Draws;
                string json = JsonUtility.ToJson(State.ToSaveData(), true);
                File.WriteAllText(SlotPath(slotIndex), json);
                PlayerPrefs.SetInt(LastSlotKey, slotIndex);
                PlayerPrefs.Save();
                Debug.Log($"[UniQuest] Partie sauvegardée : {SlotPath(slotIndex)}");
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"[UniQuest] Échec de la sauvegarde : {e.Message}");
                return false;
            }
        }

        public bool Load(int slotIndex)
        {
            var data = ReadSlot(slotIndex);
            if (data == null) return false;

            SetState(GameState.FromSaveData(Database, data));
            PlayerPrefs.SetInt(LastSlotKey, slotIndex);
            PlayerPrefs.Save();

            Time.timeScale = 1f;
            LoadScene(SceneNames.Overworld);
            return true;
        }
    }
}
