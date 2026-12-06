using UniQuest.Core;
using UniQuest.Data;
using UnityEngine;

namespace UniQuest.Game
{
    // Un PNJ qu'on peut recruter
    public class RecruitNPC : NPC
    {
        [SerializeField] private CharacterData joins;
        [Tooltip("Id de secours si la fiche est perdue")]
        [SerializeField] private string joinsId = "";
        [TextArea(2, 4)] [SerializeField] private string[] acceptLines = { "Parfait. On y va !" };
        [TextArea(2, 4)] [SerializeField] private string[] refuseLines = { "Dommage. Reviens me voir si tu changes d'avis." };

        public override void Refresh()
        {
            if (joins == null && Session != null && Session.Database != null) joins = Session.Database.FindCharacter(joinsId);
            if (joins != null && Session.State.Party.Contains(joins.id)) Hide();
        }

        protected override void AfterTalk(bool firstTime)
        {
            if (joins == null) { Debug.LogWarning($"[UniQuest] {name} n'a pas de fiche de recrue : relance UniQuest > 1. Générer le jeu.", this); return; }
            if (Session.State.Party.Contains(joins.id)) { Hide(); return; }

            if (Session.State.Party.Members.Count >= Party.MaxSize)
            {
                Say(speaker, new[] { $"Ton équipe est déjà complète ({Party.MaxSize} membres). Il n'y a plus de place pour moi." });
                return;
            }

            Ask($"{joins.displayName} veut rejoindre l'équipe. L'accepter ?", Accept, () => Say(speaker, refuseLines));
        }

        private void Accept()
        {
            if (!Session.State.Recruit(joins)) return;
            Say(speaker, acceptLines, () =>
            {
                Sprite face = joins.portrait;
                if (face == null)
                {
                    face = joins.battleSprite;
                }
                Notify($"{joins.displayName} rejoint l'équipe !", face);
                Hide();
            });
        }

        // Utilisé par le générateur
        public void SetRecruit(CharacterData data, string[] accept = null, string[] refuse = null, string id = null)
        {
            joins = data;
            joinsId = id;
            if (joinsId == null && data != null)
            {
                joinsId = data.id;
            }
            if (joinsId == null)
            {
                joinsId = "";
            }
            if (accept != null && accept.Length > 0) acceptLines = accept;
            if (refuse != null && refuse.Length > 0) refuseLines = refuse;
        }
    }
}
