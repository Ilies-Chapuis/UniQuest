using System.Collections.Generic;
using UnityEngine;
using UniQuest.Contracts;
using UniQuest.Data;

namespace UniQuest.Core
{
    // La logique du combat, sans Unity
    public class Fight
    {
        public const int ManaRegenPerRound = 2;

        private readonly Party party;
        private readonly Inventory inventory;
        private readonly IRandom rng;

        private readonly List<Enemy> enemies = new List<Enemy>();

        public IReadOnlyList<Enemy> Enemies
        {
            get { return enemies; }
        }

        public Enemy Enemy
        {
            get
            {
                foreach (var e in enemies) if (!e.IsKO) return e;
                if (enemies.Count > 0)
                {
                    return enemies[0];
                }
                else
                {
                    return null;
                }
            }
        }

        public bool AllEnemiesKO
        {
            get
            {
                foreach (var e in enemies) if (!e.IsKO) return false;
                return true;
            }
        }

        public PlayerCharacter Active { get; private set; }
        public int Round { get; private set; }
        public bool IsOver { get; private set; }
        public FightOutcome Outcome { get; private set; }

        public bool AwaitingReplacement { get; private set; }

        public bool CanFlee
        {
            get
            {
                foreach (var e in enemies) if (e.IsBoss) return false;
                return true;
            }
        }

        public Party Party
        {
            get { return party; }
        }

        public Fight(Party party, Inventory inventory, Enemy enemy, IRandom rng)
            : this(party, inventory, new List<Enemy> { enemy }, rng) { }

        public Fight(Party party, Inventory inventory, IList<Enemy> group, IRandom rng)
        {
            this.party = party;
            this.inventory = inventory;
            this.rng = rng;
            foreach (var e in group) if (e != null) enemies.Add(e);
            NameDuplicates();
        }

        // Larve A, Larve B...
        private void NameDuplicates()
        {
            var count = new Dictionary<string, int>();
            foreach (var e in enemies)
            {
                int n;
                count.TryGetValue(e.Data.displayName, out n);
                count[e.Data.displayName] = n + 1;
            }
            var seen = new Dictionary<string, int>();
            foreach (var e in enemies)
            {
                if (count[e.Data.displayName] < 2) continue;
                int n;
                seen.TryGetValue(e.Data.displayName, out n);
                seen[e.Data.displayName] = n + 1;
                e.SetNameSuffix(" " + (char)('A' + n));
            }
        }

        private List<Enemy> AliveEnemies()
        {
            var list = new List<Enemy>();
            foreach (var e in enemies) if (!e.IsKO) list.Add(e);
            return list;
        }

        public List<FightEvent> Start()
        {
            Active = party.Leader;
            Round = 1;
            var events = new List<FightEvent> { new FightEvent { Kind = FightEventKind.Started } };
            if (Active == null) Defeat(events);
            return events;
        }

        // Joue un tour complet
        public List<FightEvent> PlayRound(PlayerChoice choice)
        {
            var events = new List<FightEvent>();
            if (IsOver || AwaitingReplacement || Active == null) return events;

            var before = new List<Enemy>();
            var after = new List<Enemy>();
            foreach (var e in SortedBySpeed(AliveEnemies()))
            {
                if (EnemyGoesBefore(choice, e))
                {
                    before.Add(e);
                }
                else
                {
                    after.Add(e);
                }
            }

            bool needReplacement = false;
            foreach (var e in before)
            {
                if (IsOver || needReplacement) break;
                needReplacement = EnemyActs(e, events);
            }
            if (!IsOver && !needReplacement) PlayerActs(choice, events);
            foreach (var e in after)
            {
                if (IsOver || needReplacement) break;
                needReplacement = EnemyActs(e, events);
            }

            if (!IsOver) EndOfRound(events);

            if (!IsOver && needReplacement)
            {
                AwaitingReplacement = true;
                events.Add(new FightEvent { Kind = FightEventKind.SwitchRequired, Member = Active });
            }
            return events;
        }

        // Le joueur a choisi qui remplace le perso KO
        public List<FightEvent> ReplaceKO(PlayerCharacter member)
        {
            var events = new List<FightEvent>();
            if (!AwaitingReplacement || !CanSendIn(member)) return events;
            AwaitingReplacement = false;
            Active = member;
            events.Add(new FightEvent { Kind = FightEventKind.ActiveChanged, Member = member });
            return events;
        }

        public bool CanSendIn(PlayerCharacter member)
        {
            return member != null && !member.IsKO && member != Active && party.Contains(member);
        }

        // Le joueur joue-t-il en premier ?
        public bool PlayerGoesFirst(PlayerChoice choice)
        {
            return !EnemyGoesBefore(choice, Enemy);
        }

        private bool EnemyGoesBefore(PlayerChoice choice, Enemy enemy)
        {
            if (choice.Kind != ChoiceKind.Attack) return false;
            if (Active.Speed != enemy.Speed) return enemy.Speed > Active.Speed;
            return !rng.Chance(50);
        }

        private static List<Enemy> SortedBySpeed(List<Enemy> list)
        {
            var sorted = new List<Enemy>(list);
            for (int i = 1; i < sorted.Count; i++)
            {
                var x = sorted[i];
                int j = i - 1;
                while (j >= 0 && sorted[j].Speed < x.Speed) { sorted[j + 1] = sorted[j]; j--; }
                sorted[j + 1] = x;
            }
            return sorted;
        }

        private void PlayerActs(PlayerChoice choice, List<FightEvent> events)
        {
            switch (choice.Kind)
            {
                case ChoiceKind.Attack: PlayerAttacks(choice.Attack, choice.Target, events); break;
                case ChoiceKind.Item: PlayerUsesItem(choice.Item, events); break;
                case ChoiceKind.Switch: PlayerSwitches(choice.Member, events); break;
                case ChoiceKind.Flee: PlayerFlees(events); break;
            }
        }

        private void PlayerAttacks(Attack attack, Enemy target, List<FightEvent> events)
        {
            if (attack == null || !attack.CanBeUsedBy(Active))
            {
                Info(events, $"{Active.Name} hésite... et ne fait rien.");
                return;
            }

            if (target == null || target.IsKO || !enemies.Contains(target)) target = Enemy;

            events.Add(Act(Active, target, attack));
            if (AllEnemiesKO) Victory(events);
        }

        private void PlayerUsesItem(IItemInfo item, List<FightEvent> events)
        {
            var result = inventory.UseOn(item, Active, inFight: true);
            if (!result.Success)
            {
                Info(events, result.Message);
                return;
            }

            var action = new ActionResult
            {
                Actor = Active,
                Target = Active,
                ActionName = item.Name,
                Damage = -result.HPGained,
            };
            if (result.HPGained == 0 && !string.IsNullOrEmpty(result.Message))
                action.CustomMessage = $"{Active.Name} utilise {item.Name} ! {result.Message}";

            events.Add(new FightEvent { Kind = FightEventKind.Action, Action = action });
        }

        private void PlayerSwitches(PlayerCharacter member, List<FightEvent> events)
        {
            if (!CanSendIn(member)) { Info(events, "Ce membre ne peut pas combattre."); return; }
            Active = member;
            events.Add(new FightEvent { Kind = FightEventKind.ActiveChanged, Member = member });
        }

        private void PlayerFlees(List<FightEvent> events)
        {
            if (!CanFlee) { Info(events, "Impossible de fuir face à ce monstre !"); return; }

            var chaser = SortedBySpeed(AliveEnemies())[0];
            if (rng.Chance(FleeChance(Active, chaser)))
            {
                End(events, new FightOutcome { PlayerFled = true });
            }
            else
            {
                Info(events, $"Impossible de fuir ! {chaser.Name} vous barre la route.");
            }
        }

        // Chance de fuite selon la vitesse
        public static int FleeChance(Character runner, Character chaser)
        {
            int chance = 50 + (runner.Speed - chaser.Speed) * 5;
            return Mathf.Clamp(chance, 20, 95);
        }

        // Un ennemi joue
        private bool EnemyActs(Enemy enemy, List<FightEvent> events)
        {
            if (enemy.IsKO || IsOver) return false;

            var decision = enemy.Brain.Decide(enemy, Active, rng);
            var attack = decision.Attack;
            if (decision.Reason != null) Info(events, decision.Reason);
            if (attack == null)
            {
                Info(events, $"{enemy.Name} se tortille sans rien faire.");
                return false;
            }

            events.Add(Act(enemy, Active, attack));

            if (!Active.IsKO) return false;
            if (party.IsWiped)
            {
                Defeat(events);
                return false;
            }
            return true;
        }

        // Applique une attaque et décrit le résultat pour l'UI
        private FightEvent Act(Character actor, Character target, Attack attack)
        {
            attack.PayCost(actor);
            var result = new ActionResult { Actor = actor, ActionName = attack.Name };

            var heal = attack as HealingSpell;
            if (heal != null)
            {
                result.Target = actor;
                result.Damage = -actor.Heal(heal.HealAmount(actor));
                if (result.Damage == 0) result.CustomMessage = $"{actor.Name} utilise {attack.Name} ! Mais il est déjà en pleine forme.";
            }
            else
            {
                result.Target = target;
                var roll = DamageCalculator.Roll(actor, target, attack, rng);
                result.IsMiss = !roll.Hit;
                result.IsCritical = roll.Critical;
                result.Effectiveness = roll.Effectiveness;
                if (roll.Hit)
                {
                    result.Damage = target.TakeDamage(roll.Damage);
                }
                else
                {
                    result.Damage = 0;
                }
            }
            return new FightEvent { Kind = FightEventKind.Action, Action = result };
        }

        private void EndOfRound(List<FightEvent> events)
        {
            Round++;

            foreach (var m in party.PlayerMembers)
                if (!m.IsKO) m.RestoreMana(ManaRegenPerRound);

            var alive = AliveEnemies();
            foreach (var enemy in alive)
            {
                if (alive.Count > 1) continue;
                enemy.EndRound();
                if (!enemy.ShouldEvolve) continue;
                string before = enemy.Name;
                Info(events, $"{before} se tord, gonfle... et se met à muer !");
                enemy.Evolve();
                events.Add(new FightEvent { Kind = FightEventKind.EnemyChanged, Enemy = enemy });
                Info(events, $"{before} est devenue {enemy.Name} !");
            }
        }

        private void Victory(List<FightEvent> events)
        {
            int xp = 0, gold = 0;
            var drops = new List<IItemInfo>();
            foreach (var enemy in enemies)
            {
                xp += enemy.XPReward;
                gold += enemy.GoldReward;
                foreach (var d in enemy.RollDrops(rng))
                {
                    inventory.Add(d.Key, d.Value);
                    drops.Add(new DroppedItem(d.Key, d.Value));
                }
            }

            inventory.AddGold(gold);

            // L'XP d'abord : les montées de niveau font partie du résultat
            var levelUps = new List<string>();
            foreach (var m in party.PlayerMembers)
                levelUps.AddRange(m.GainXP(xp));

            End(events, new FightOutcome { PlayerWon = true, ExperienceGained = xp, GoldGained = gold, Drops = drops, LevelUps = levelUps });
        }

        private void Defeat(List<FightEvent> events)
        {
            End(events, new FightOutcome { PlayerWon = false });
        }

        private void End(List<FightEvent> events, FightOutcome outcome)
        {
            IsOver = true;
            Outcome = outcome;
            party.ClearBoosts();
            events.Add(new FightEvent { Kind = FightEventKind.Ended, Outcome = outcome });
        }

        private static void Info(List<FightEvent> events, string message)
        {
            events.Add(new FightEvent { Kind = FightEventKind.Info, Message = message });
        }
    }
}
