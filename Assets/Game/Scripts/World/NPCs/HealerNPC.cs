namespace UniQuest.Game
{
    // PNJ qui soigne l'équipe
    public class HealerNPC : NPC
    {
        protected override void AfterTalk(bool firstTime)
        {
            Session.State.Party.RestoreAll();
            Notify("Toute l'équipe est soignée.");
        }
    }
}
