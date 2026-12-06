using System.Collections.Generic;
using UniQuest.Core;
using UniQuest.Data;

namespace UniQuest.Tests
{
    // Raccourcis partagés par les tests
    public static class TestHelpers
    {
        // Le contenu complet du jeu, recréé à chaque appel
        public static DefaultContent Content()
        {
            return DefaultContent.Build();
        }

        public static PlayerCharacter Trochu(DefaultContent c, int level = 1)
        {
            return new PlayerCharacter(c.Characters["trochu"], level);
        }

        public static Party PartyOf(params PlayerCharacter[] members)
        {
            var p = new Party();
            foreach (var m in members) p.Add(m);
            return p;
        }

        // Joue le combat jusqu'au bout
        public static List<FightEvent> AutoPlay(Fight fight, int maxRounds = 200)
        {
            var log = new List<FightEvent>(fight.Start());
            for (int i = 0; i < maxRounds && !fight.IsOver; i++)
            {
                if (fight.AwaitingReplacement)
                {
                    foreach (var m in fight.Party.PlayerMembers)
                        if (fight.CanSendIn(m)) { log.AddRange(fight.ReplaceKO(m)); break; }
                    continue;
                }
                log.AddRange(fight.PlayRound(PlayerChoice.UseAttack(fight.Active.AttackList[0])));
            }
            return log;
        }

        // Résumé texte d'un combat, pour comparer deux combats
        public static string Describe(List<FightEvent> events)
        {
            var parts = new List<string>();
            foreach (var e in events)
            {
                if (e.Kind == FightEventKind.Action)
                    parts.Add($"{e.Action.Actor.Name}>{e.Action.Target.Name}:{e.Action.ActionName}:{e.Action.Damage}:{e.Action.IsMiss}:{e.Action.IsCritical}");
                else
                    parts.Add(e.ToString());
            }
            return string.Join("|", parts.ToArray());
        }
    }
}
