using UnityEngine;
using UniQuest.Data;

namespace UniQuest.Game
{
    // Un personnage qui parle quand on l'interroge
    public class NPC : MapEntity
    {
        [Tooltip("Identifiant unique : mémorise qu'on lui a déjà parlé (sauvegardé)")]
        [SerializeField] protected string npcId = "pnj";
        [Tooltip("Nom affiché au-dessus du texte. Vide = pancarte / narration")]
        [SerializeField] protected string speaker = "Villageois";
        [TextArea(2, 4)] [SerializeField] protected string[] lines = { "Bonjour !" };
        [Tooltip("Ce qu'il dit les fois suivantes (vide = la même chose)")]
        [TextArea(2, 4)] [SerializeField] protected string[] linesAfterFirstTalk = new string[0];

        protected string TalkedFlag
        {
            get { return "talked:" + npcId; }
        }

        public override void Interact(UniQuest.Gameplay.PlayerController player)
        {
            bool firstTime = !Session.State.HasFlag(TalkedFlag);
            // Pas la première fois : les répliques suivantes, s'il y en a
            string[] text = lines;
            if (!firstTime && linesAfterFirstTalk != null && linesAfterFirstTalk.Length > 0)
            {
                text = linesAfterFirstTalk;
            }

            Session.State.SetFlag(TalkedFlag);
            Say(speaker, text, () => AfterTalk(firstTime));
        }

        // Ce qui se passe une fois le dialogue terminé
        protected virtual void AfterTalk(bool firstTime) { }

        // Utilisé par le générateur
        public void Configure(string id, string speakerName, string[] text, string[] textAfter = null)
        {
            npcId = id;
            speaker = speakerName;
            lines = text;
            linesAfterFirstTalk = textAfter ?? new string[0];
        }
    }
}
