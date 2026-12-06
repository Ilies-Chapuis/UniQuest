using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniQuest.Contracts;

namespace UniQuest.UI
{
    // Met en scène le combat
    public class FightUI : MonoBehaviour
    {
        [Header("Gameplay (vide = recherche automatique dans la scène)")]
        [SerializeField] private MonoBehaviour fightSource;
        [SerializeField] private MonoBehaviour inventorySource;

        [Header("Combattants")]
        [Tooltip("Une ligne par membre possible dans la fenêtre d'équipe (nom, PV, PM)")]
        [SerializeField] private CharacterHUD[] partyRows = new CharacterHUD[0];
        [Tooltip("Surbrillance de la ligne du membre qui combat, une par ligne")]
        [SerializeField] private GameObject[] rowHighlights = new GameObject[0];
        [Tooltip("Une ligne par ennemi possible dans la fenêtre des ennemis (nom, PV)")]
        [SerializeField] private CharacterHUD[] enemyRows = new CharacterHUD[0];
        [SerializeField] private PartyLineup lineup;
        [SerializeField] private EnemyFormation enemies;
        [SerializeField] private TargetMenu targetMenu;
        [SerializeField] private DamagePopup popups;

        [Header("Menus et textes")]
        [SerializeField] private FightLog log;
        [SerializeField] private ActionMenu actionMenu;
        [SerializeField] private AttackMenu attackMenu;
        [SerializeField] private FightItemMenu itemMenu;
        [SerializeField] private PartySelectPanel partySelect;
        [SerializeField] private GameOverScreen gameOverScreen;

        [Header("Ambiance (optionnel)")]
        [Tooltip("Image de fond teintée en rouge contre un ennemi évolué ou un boss")]
        [SerializeField] private Image backgroundTint;
        [SerializeField] private Color normalTint = Color.white;
        [SerializeField] private Color eliteTint = new Color32(0xFF, 0xB0, 0xB0, 0xFF);

        public event Action<FightOutcome> OnEndSequenceFinished;

        private IFightController fight;
        private IInventory inventory;
        private readonly Queue<Func<IEnumerator>> steps = new Queue<Func<IEnumerator>>();
        private Coroutine runner;

        private void Awake()
        {
            fight = UIServices.Resolve<IFightController>(fightSource);
            inventory = UIServices.Resolve<IInventory>(inventorySource);
            if (fight == null)
            {
                Debug.LogError("[FightUI] Aucun IFightController trouvé dans la scène. " +
                               "Ajoute le FightManager (ou FakeFightController pour tester).", this);
                enabled = false;
                return;
            }

            fight.OnFightStarted += HandleFightStarted;
            fight.OnPlayerTurn += HandlePlayerTurn;
            fight.OnActionPerformed += HandleActionPerformed;
            fight.OnSwitchRequired += HandleSwitchRequired;
            fight.OnActivePlayerChanged += HandleActivePlayerChanged;
            fight.OnEnemyChanged += HandleEnemyChanged;
            fight.OnInfoMessage += HandleInfoMessage;
            fight.OnFightEnded += HandleFightEnded;

            actionMenu.OnAttack += ChooseAttack;
            actionMenu.OnMagic += ChooseMagic;
            actionMenu.OnItem += ChooseItem;
            actionMenu.OnTeam += ChooseTeam;
            actionMenu.OnFlee += ChooseFlee;
            attackMenu.OnAttackChosen += SubmitAttack;
            itemMenu.OnItemChosen += SubmitItem;

            foreach (var row in partyRows) if (row != null) row.SetDeferred(true);
            foreach (var row in enemyRows) if (row != null) row.SetDeferred(true);
        }

        private void OnDestroy()
        {
            if (fight == null) return;
            fight.OnFightStarted -= HandleFightStarted;
            fight.OnPlayerTurn -= HandlePlayerTurn;
            fight.OnActionPerformed -= HandleActionPerformed;
            fight.OnSwitchRequired -= HandleSwitchRequired;
            fight.OnActivePlayerChanged -= HandleActivePlayerChanged;
            fight.OnEnemyChanged -= HandleEnemyChanged;
            fight.OnInfoMessage -= HandleInfoMessage;
            fight.OnFightEnded -= HandleFightEnded;
        }

        private void Enqueue(Func<IEnumerator> step)
        {
            steps.Enqueue(step);
            if (runner == null) runner = StartCoroutine(RunSteps());
        }

        private IEnumerator RunSteps()
        {
            yield return null;

            while (steps.Count > 0)
                yield return steps.Dequeue()();

            runner = null;
            fight.NotifyUIReady();
        }

        private void HandleFightStarted()
        {
            bool elite = fight.IsEliteEnemy;
            BindParty();
            BindEnemyRows();
            lineup.Bind(fight.Team, fight.ActivePlayer);
            enemies.Bind(fight.Enemies, fight.IsElite);
            if (backgroundTint != null) {
                if (elite)
                {
                    backgroundTint.color = eliteTint;
                }
                else
                {
                    backgroundTint.color = normalTint;
                }
            }

            Enqueue(() => log.Say(FightMessages.Intro(fight.Enemies, elite)));
        }

        private void HandlePlayerTurn(ICombatant player)
        {
            Enqueue(() => OpenActionMenu(player));
        }

        private void HandleActionPerformed(ActionResult result)
        {
            Enqueue(() => PlayAction(result));
        }

        private void HandleSwitchRequired(ICombatant koMember)
        {
            Enqueue(() => AskReplacement(koMember));
        }

        private void HandleActivePlayerChanged(ICombatant newActive)
        {
            Enqueue(() => SwitchIn(newActive));
        }

        private void HandleEnemyChanged(ICombatant enemy)
        {
            Enqueue(() => EnemyChanges(enemy));
        }

        private void HandleInfoMessage(string message)
        {
            Enqueue(() => log.Say(message));
        }

        private void HandleFightEnded(FightOutcome outcome)
        {
            Enqueue(() => EndSequence(outcome));
        }

        private IEnumerator OpenActionMenu(ICombatant player)
        {
            FlushHUDs();
            log.Prompt(FightMessages.Prompt(player));

            bool canSwitch = false;
            foreach (var m in fight.Team)
                if (!m.IsKO && m != fight.ActivePlayer) { canSwitch = true; break; }

            actionMenu.Show(
                canUseMagic: AttackMenu.Available(player, true).Count > 0,
                hasItems: FightItemMenu.Usable(inventory).Count > 0,
                canSwitch: canSwitch,
                canFlee: fight.CanFlee);
            yield break;
        }

        private IEnumerator PlayAction(ActionResult r)
        {
            var actorView = ViewFor(r.Actor);
            var targetView = ViewFor(r.Target);
            var messages = FightMessages.Describe(r);

            if (actorView != null) StartCoroutine(actorView.Lunge());
            ManaFor(r.Actor);
            yield return log.Say(messages[0]);

            if (targetView != null)
            {
                if (r.IsMiss)
                {
                    Popup(targetView, "Raté", DamagePopup.MissColor);
                    yield return targetView.Miss();
                }
                else if (r.Damage > 0)
                {
                    Color color = DamagePopup.DamageColor;
                    if (r.IsCritical)
                    {
                        color = DamagePopup.CriticalColor;
                    }
                    Popup(targetView, r.Damage.ToString(), color, r.IsCritical);
                    yield return targetView.Hit();
                }
                else if (r.Damage < 0)
                {
                    Popup(targetView, (-r.Damage).ToString(), DamagePopup.HealColor);
                    yield return new WaitForSecondsRealtime(0.25f);
                }
            }
            if (!r.IsMiss) DamageFor(r.Target, r.Damage);
            lineup.RefreshKO();

            for (int i = 1; i < messages.Count; i++)
            {
                bool isKOMessage = r.Target != null && r.Target.IsKO && i == messages.Count - 1;
                if (isKOMessage && targetView != null) yield return targetView.Faint();
                yield return log.Say(messages[i]);
            }
        }

        private IEnumerator AskReplacement(ICombatant koMember)
        {
            FlushHUDs();
            bool done = false;
            partySelect.Show(
                title: $"{koMember.Name} est KO ! Qui prend le relais ?",
                members: fight.Team,
                canPick: m => !m.IsKO,
                picked: m => { done = true; fight.PlayerSwitch(m); },
                allowCancel: false,
                hint: "Si toute l'équipe est KO, c'est Game Over.");
            while (!done) yield return null;
        }

        private IEnumerator SwitchIn(ICombatant newActive)
        {
            HighlightActive();
            yield return lineup.SetActive(newActive);
            yield return log.Say(FightMessages.SwitchIn(newActive));
        }

        // Un ennemi a évolué
        private IEnumerator EnemyChanges(ICombatant enemy)
        {
            bool elite = fight.IsEliteEnemy;
            var view = enemies.ViewFor(enemy);
            if (view != null) yield return view.Hit();
            foreach (var row in enemyRows)
                if (row != null && row.Character == enemy) { row.Bind(enemy); row.SetElite(fight.IsElite(enemy)); }
            enemies.Rebind(enemy, fight.IsElite(enemy));
            if (backgroundTint != null) {
                if (elite)
                {
                    backgroundTint.color = eliteTint;
                }
                else
                {
                    backgroundTint.color = normalTint;
                }
            }
        }

        private IEnumerator EndSequence(FightOutcome outcome)
        {
            CloseMenus();
            FlushHUDs();

            if (outcome.PlayerFled)
            {
                yield return log.Say(FightMessages.Fled);
            }
            else if (outcome.PlayerWon)
            {
                yield return log.Say(FightMessages.Victory);
                if (outcome.ExperienceGained > 0) yield return log.Say(FightMessages.Experience(outcome.ExperienceGained));
                if (outcome.GoldGained > 0) yield return log.Say(FightMessages.Gold(outcome.GoldGained));
                FlushHUDs();
                if (outcome.LevelUps != null)
                    foreach (var line in outcome.LevelUps) yield return log.Say(line);
                if (outcome.Drops != null)
                    foreach (var drop in outcome.Drops) yield return log.Say(FightMessages.Drop(drop));
            }
            else
            {
                yield return log.Say(FightMessages.Defeat);
                if (gameOverScreen != null) gameOverScreen.Open();
                yield break;
            }

            OnEndSequenceFinished?.Invoke(outcome);
        }

        private void ChooseAttack()
        {
            var attacks = AttackMenu.Available(fight.ActivePlayer, false);
            if (attacks.Count == 1) SubmitAttack(attacks[0]);
            else attackMenu.Show(fight.ActivePlayer, false);
        }

        private void ChooseMagic()
        {
            attackMenu.Show(fight.ActivePlayer, true);
        }

        private void ChooseItem()
        {
            itemMenu.Show(inventory);
        }

        private void ChooseTeam()
        {
            var active = fight.ActivePlayer;
            partySelect.Show(
                title: "Qui envoyer au combat ?",
                members: fight.Team,
                canPick: m => !m.IsKO && m != active,
                picked: m => { CloseMenus(); fight.PlayerSwitch(m); },
                allowCancel: true,
                active: active);
        }

        private void ChooseFlee()
        {
            CloseMenus();
            fight.PlayerFlee();
        }

        // Attaque choisie (cible si plusieurs ennemis)
        private void SubmitAttack(IAttackInfo attack)
        {
            int alive = 0;
            foreach (var e in fight.Enemies) if (!e.IsKO) alive++;
            if (attack.TargetsSelf || alive <= 1 || targetMenu == null)
            {
                CloseMenus();
                fight.PlayerAttack(attack);
                return;
            }

            targetMenu.Show(fight.Enemies, enemies.ViewFor,
                target => { CloseMenus(); fight.PlayerAttack(attack, target); },
                () => { });
        }

        // Lignes des ennemis
        private void BindEnemyRows()
        {
            var group = fight.Enemies;
            for (int i = 0; i < enemyRows.Length; i++)
            {
                if (enemyRows[i] == null) continue;
                ICombatant e = null;
                if (group != null && i < group.Count)
                {
                    e = group[i];
                }
                enemyRows[i].Bind(e);
                if (e != null) enemyRows[i].SetElite(fight.IsElite(e));
            }
        }

        private void SubmitItem(IItemInfo item)
        {
            CloseMenus();
            fight.PlayerUseItem(item);
        }

        private void CloseMenus()
        {
            if (targetMenu != null) targetMenu.Close();
            attackMenu.Close();
            itemMenu.Close();
            partySelect.Close();
            actionMenu.Close();
        }

        private void FlushHUDs()
        {
            foreach (var row in partyRows) if (row != null && row.gameObject.activeSelf) row.Flush();
            foreach (var row in enemyRows) if (row != null && row.gameObject.activeSelf) row.Flush();
        }

        private BattlerView ViewFor(ICombatant c)
        {
            if (c == null) return null;
            return enemies.ViewFor(c) ?? lineup.ViewFor(c);
        }

        // Le lanceur : seulement ses PM, pas les coups qu'il prendra plus tard dans le tour
        private void ManaFor(ICombatant c)
        {
            foreach (var row in partyRows)
                if (row != null && c != null && row.Character == c) row.FlushMana();
        }

        // La cible : seulement les dégâts de cette action
        private void DamageFor(ICombatant c, int damage)
        {
            if (c == null) return;
            foreach (var row in enemyRows)
                if (row != null && row.Character == c) row.ShowDamage(damage);
            foreach (var row in partyRows)
                if (row != null && row.Character == c) row.ShowDamage(damage);
        }

        // Lignes de l'équipe
        private void BindParty()
        {
            var team = fight.Team;
            for (int i = 0; i < partyRows.Length; i++)
            {
                if (partyRows[i] == null) continue;
                ICombatant member = null;
                if (team != null && i < team.Count)
                {
                    member = team[i];
                }
                partyRows[i].Bind(member);
            }
            HighlightActive();
        }

        private void HighlightActive()
        {
            for (int i = 0; i < rowHighlights.Length && i < partyRows.Length; i++)
            {
                if (rowHighlights[i] == null) continue;
                var row = partyRows[i];
                rowHighlights[i].SetActive(row != null && row.Character != null && row.Character == fight.ActivePlayer);
            }
        }

        private void Popup(BattlerView view, string text, Color color, bool big = false)
        {
            if (popups != null && view != null) popups.Show(view.Rect, text, color, big);
        }
    }
}
