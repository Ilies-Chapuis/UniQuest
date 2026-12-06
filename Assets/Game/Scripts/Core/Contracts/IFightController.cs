using System;
using System.Collections.Generic;

namespace UniQuest.Contracts
{
    // Le combat vu par l'UI
    public interface IFightController
    {
        ICombatant ActivePlayer { get; }
        ICombatant Enemy { get; }
        IReadOnlyList<ICombatant> Enemies { get; }
        IReadOnlyList<ICombatant> Team { get; }
        bool IsEliteEnemy { get; }
        bool IsElite(ICombatant enemy);
        bool CanFlee { get; }

        event Action OnFightStarted;

        event Action<ICombatant> OnPlayerTurn;

        event Action<ActionResult> OnActionPerformed;

        event Action<ICombatant> OnSwitchRequired;

        event Action<ICombatant> OnActivePlayerChanged;

        event Action<ICombatant> OnEnemyChanged;

        event Action<string> OnInfoMessage;

        event Action<FightOutcome> OnFightEnded;

        void PlayerAttack(IAttackInfo attack);
        // Attaque une cible précise
        void PlayerAttack(IAttackInfo attack, ICombatant target);
        void PlayerUseItem(IItemInfo item);
        void PlayerSwitch(ICombatant newActive);
        void PlayerFlee();

        // L'UI a fini d'afficher
        void NotifyUIReady();
    }
}
