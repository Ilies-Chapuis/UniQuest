using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace UniQuest.UI
{
    // Les touches lues directement par l'UI
    public static class UIInput
    {
        private static int lastBackFrame = -1;
        private static int lastConfirmFrame = -1;

        public static bool TryConsumeCancel()
        {
            if (!CancelPressed || lastBackFrame == Time.frameCount) return false;
            lastBackFrame = Time.frameCount;
            return true;
        }

        public static bool TryConsumePause()
        {
            if (!PausePressed || lastBackFrame == Time.frameCount) return false;
            lastBackFrame = Time.frameCount;
            return true;
        }

        public static bool TryConsumeConfirm()
        {
            if (!ConfirmPressed || lastConfirmFrame == Time.frameCount) return false;
            lastConfirmFrame = Time.frameCount;
            return true;
        }

        // Marque la touche de validation comme utilisée
        public static void MarkConfirmUsed()
        {
            lastConfirmFrame = Time.frameCount;
        }

        public static bool ConfirmPressed
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                var k = Keyboard.current;
                return k != null && (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame
                || k.spaceKey.wasPressedThisFrame || k.zKey.wasPressedThisFrame);
#else
                return Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)
                || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Z);
#endif
            }
        }

        public static bool CancelPressed
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                var k = Keyboard.current;
                return k != null && (k.escapeKey.wasPressedThisFrame || k.backspaceKey.wasPressedThisFrame
                || k.xKey.wasPressedThisFrame);
#else
                return Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Backspace)
                || Input.GetKeyDown(KeyCode.X);
#endif
            }
        }

        public static bool PreviousTabPressed
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                var k = Keyboard.current;
                return k != null && (k.qKey.wasPressedThisFrame || k.pageUpKey.wasPressedThisFrame);
#else
                return Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown(KeyCode.PageUp);
#endif
            }
        }

        public static bool NextTabPressed
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                var k = Keyboard.current;
                return k != null && (k.eKey.wasPressedThisFrame || k.pageDownKey.wasPressedThisFrame);
#else
                return Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.PageDown);
#endif
            }
        }

        public static bool PausePressed
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                var k = Keyboard.current;
                return k != null && k.escapeKey.wasPressedThisFrame;
#else
                return Input.GetKeyDown(KeyCode.Escape);
#endif
            }
        }
    }
}
