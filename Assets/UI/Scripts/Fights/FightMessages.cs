using System.Collections.Generic;
using UniQuest.Contracts;

namespace UniQuest.UI
{
    // Tous les textes de combat au même endroit
    public static class FightMessages
    {
        public const string GoofyHeroName = "Trochu";

        // Message d'ouverture
        public static string Intro(IReadOnlyList<ICombatant> enemies, bool elite)
        {
            if (enemies == null || enemies.Count == 0) return "";
            if (enemies.Count == 1) return Intro(enemies[0], elite);
            string names = enemies[0].Name;
            for (int i = 1; i < enemies.Count; i++)
                // « A, B et C »
                if (i == enemies.Count - 1)
                {
                    names += " et " + enemies[i].Name;
                }
                else
                {
                    names += ", " + enemies[i].Name;
                }
            if (elite)
            {
                return $"{names} vous encerclent. Ça sent très mauvais.";
            }
            else
            {
                return $"Une meute surgit des ténèbres : {names} !";
            }
        }

        public static string Intro(ICombatant enemy, bool elite)
        {
            if (elite)
            {
                return $"{enemy.Name} se dresse devant vous. Ça sent très mauvais.";
            }
            else
            {
                return $"{enemy.Name} surgit des ténèbres !";
            }
        }

        public static string Prompt(ICombatant player)
        {
            return $"Que doit faire {player.Name} ?";
        }

        // Une action en plusieurs messages
        public static List<string> Describe(ActionResult r)
        {
            var list = new List<string>();
            if (!string.IsNullOrEmpty(r.CustomMessage))
            {
                list.Add(r.CustomMessage);
                return list;
            }

            string actor;
            if (r.Actor != null)
            {
                actor = r.Actor.Name;
            }
            else
            {
                actor = "???";
            }
            string target;
            if (r.Target != null)
            {
                target = r.Target.Name;
            }
            else
            {
                target = "???";
            }

            if (actor == GoofyHeroName && r.ActionName == "Coup de casque")
                list.Add($"{actor} frappe avec son casque. Ça marche, étonnamment.");
            else
                list.Add($"{actor} utilise {r.ActionName} !");

            if (r.IsMiss)
            {
                if (actor == GoofyHeroName)
                {
                    list.Add("Il rate. Il fait semblant que c'était voulu.");
                }
                else
                {
                    list.Add("Mais ça rate.");
                }
                return list;
            }

            if (r.IsCritical) list.Add("Coup critique !");
            if (r.Effectiveness == Effectiveness.SuperEffective) list.Add("C'est super efficace !");
            else if (r.Effectiveness == Effectiveness.NotVeryEffective) list.Add("Ce n'est pas très efficace...");

            if (r.Damage > 0) list.Add($"{target} perd {r.Damage} PV.");
            else if (r.Damage < 0) list.Add($"{target} récupère {-r.Damage} PV.");

            if (r.Target != null && r.Target.IsKO) list.Add(KO(r.Target));
            return list;
        }

        public static string KO(ICombatant c)
        {
            if (c.Name == GoofyHeroName)
            {
                return $"{c.Name} s'effondre en criant « C'ÉTAIT UN PIÈGE ! »";
            }
            else
            {
                return $"{c.Name} est KO !";
            }
        }

        public static string SwitchIn(ICombatant c)
        {
            return $"À toi, {c.Name} !";
        }

        public static string Victory
        {
            get { return "Victoire !"; }
        }

        public static string Experience(int xp)
        {
            return $"L'équipe gagne {xp} XP.";
        }

        public static string Gold(int gold)
        {
            return $"Vous ramassez {gold} pièces d'or.";
        }

        public static string Drop(IItemInfo item)
        {
            return $"Butin : {item.Name}.";
        }

        public static string Fled
        {
            get { return "Vous prenez la fuite. Sans aucune honte."; }
        }

        public static string Defeat
        {
            get { return "Toute l'équipe est KO..."; }
        }
    }
}
