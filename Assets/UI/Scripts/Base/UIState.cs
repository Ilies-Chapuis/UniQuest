using System;

namespace UniQuest.UI
{
    // L'UI bloque-t-elle le jeu ?
    public static class UIState
    {
        private static int blockers;

        public static bool BlocksGameplay
        {
            get { return blockers > 0; }
        }

        public static event Action<bool> OnBlockingChanged;

        public static void Push()
        {
            blockers++;
            if (blockers == 1) OnBlockingChanged?.Invoke(true);
        }

        public static void Pop()
        {
            if (blockers == 0) return;
            blockers--;
            if (blockers == 0) OnBlockingChanged?.Invoke(false);
        }

        // Remise à zéro (changement de scène)
        public static void Reset()
        {
            bool was = blockers > 0;
            blockers = 0;
            if (was) OnBlockingChanged?.Invoke(false);
        }
    }
}
