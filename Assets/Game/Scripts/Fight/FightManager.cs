using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniQuest.Contracts;
using UniQuest.Core;
using UniQuest.Data;

namespace UniQuest.Game
{
    // Relie le combat et l'UI
    public class FightManager : MonoBehaviour, IFightController
    {
        [Header("Test (scène de combat lancée seule)")]
        [Tooltip("Ennemi utilisé quand on lance la scène Fight directement depuis l'éditeur")]
        [SerializeField] private EnemyData testEnemy;
        [Tooltip("Délai avant le retour sur la carte, une fois les messages lus")]
        [SerializeField] private float returnDelay = 0.4f;

        private GameSession session;
        private Fight fight;
        private PendingEncounter encounter;

        private bool uiReady;
        private PlayerChoice? pendingChoice;
        private PlayerCharacter pendingReplacement;
        private readonly List<ICombatant> enemyList = new List<ICombatant>();

        public ICombatant ActivePlayer
        {
            get { return fight?.Active; }
        }

        public ICombatant Enemy
        {
            get { return fight?.Enemy; }
        }

        public IReadOnlyList<ICombatant> Enemies
        {
            get { return enemyList; }
        }

        public IReadOnlyList<ICombatant> Team
        {
            get { return session.State.Party.Members; }
        }

        public bool IsEliteEnemy
        {
            get
            {
                if (fight == null) return false;
                foreach (var e in fight.Enemies) if (e.IsElite) return true;
                return false;
            }
        }

        public bool CanFlee
        {
            get { return fight != null && fight.CanFlee; }
        }

        public bool IsElite(ICombatant enemy)
        {
            return enemy is Enemy && ((Enemy)enemy).IsElite;
        }

        public event Action OnFightStarted;
        public event Action<ICombatant> OnPlayerTurn;
        public event Action<ActionResult> OnActionPerformed;
        public event Action<ICombatant> OnSwitchRequired;
        public event Action<ICombatant> OnActivePlayerChanged;
        public event Action<ICombatant> OnEnemyChanged;
        public event Action<string> OnInfoMessage;
        public event Action<FightOutcome> OnFightEnded;

        private void Awake()
        {
            session = GameSession.Instance;
            session.EnsureGame();

            encounter = session.TakeEncounter() ?? new PendingEncounter { Enemy = testEnemy ?? FirstEnemy() };
            var state = session.State;

            if (state.Party.IsWiped) state.Party.RestoreAll();

            var group = new List<Enemy>();
            if (encounter.Group != null && encounter.Group.Count > 0)
                foreach (var data in encounter.Group) { if (data != null) group.Add(new Enemy(data)); }
            else group.Add(new Enemy(encounter.Enemy));
            fight = new Fight(state.Party, state.Inventory, group, state.Rng);
            foreach (var e in fight.Enemies) enemyList.Add(e);
        }

        private EnemyData FirstEnemy()
        {
            var db = session.Database;
            if (db.enemies.Length > 0)
            {
                return db.enemies[0];
            }
            else
            {
                return null;
            }
        }

        private void Start()
        {
            StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            yield return null;
            yield return Play(fight.Start());

            while (!fight.IsOver)
            {
                pendingChoice = null;
                uiReady = false;
                OnPlayerTurn?.Invoke(fight.Active);
                while (pendingChoice == null) yield return null;

                var choice = pendingChoice.Value;
                pendingChoice = null;
                yield return Play(fight.PlayRound(choice));
            }

            var outcome = fight.Outcome;
            if (outcome.PlayerWon || outcome.PlayerFled)
            {
                yield return new WaitForSecondsRealtime(returnDelay);
                session.EndFight(outcome, encounter);
            }
        }

        // Rejoue un tour, événement par événement
        private IEnumerator Play(List<FightEvent> events)
        {
            foreach (var e in events)
            {
                uiReady = false;
                switch (e.Kind)
                {
                    case FightEventKind.Started: OnFightStarted?.Invoke(); break;
                    case FightEventKind.Action: OnActionPerformed?.Invoke(e.Action); break;
                    case FightEventKind.Info: OnInfoMessage?.Invoke(e.Message); break;
                    case FightEventKind.ActiveChanged: OnActivePlayerChanged?.Invoke(e.Member); break;
                    case FightEventKind.EnemyChanged: OnEnemyChanged?.Invoke(e.Enemy ?? fight.Enemy); break;
                    case FightEventKind.Ended: OnFightEnded?.Invoke(e.Outcome); break;

                    case FightEventKind.SwitchRequired:
                        pendingReplacement = null;
                        OnSwitchRequired?.Invoke(e.Member);
                        while (pendingReplacement == null) yield return null;
                        while (!uiReady) yield return null;
                        var next = pendingReplacement;
                        pendingReplacement = null;
                        yield return Play(fight.ReplaceKO(next));
                        continue;
                }
                while (!uiReady) yield return null;
            }
        }

        public void NotifyUIReady()
        {
            uiReady = true;
        }

        public void PlayerAttack(IAttackInfo attack)
        {
            PlayerAttack(attack, null);
        }

        public void PlayerAttack(IAttackInfo attack, ICombatant target)
        {
            var a = attack as Attack;
            if (a != null) pendingChoice = PlayerChoice.UseAttack(a, target as Enemy);
        }

        public void PlayerUseItem(IItemInfo item)
        {
            pendingChoice = PlayerChoice.UseItem(item);
        }

        public void PlayerSwitch(ICombatant newActive)
        {
            var member = newActive as PlayerCharacter;
            if (member == null) return;
            if (fight.AwaitingReplacement) pendingReplacement = member;
            else pendingChoice = PlayerChoice.SwitchTo(member);
        }

        public void PlayerFlee()
        {
            pendingChoice = PlayerChoice.Flee();
        }
    }
}
