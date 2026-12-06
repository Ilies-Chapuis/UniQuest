using UnityEngine;

namespace UniQuest.UI
{
    // Ouvre le menu pause avec Échap, sur la carte uniquement
    public class PauseController : MonoBehaviour
    {
        [SerializeField] private PauseMenu pauseMenu;
        [Tooltip("Met le jeu en pause (Time.timeScale = 0) pendant que le menu est ouvert")]
        [SerializeField] private bool freezeTime = true;

        private void OnEnable()
        {
            pauseMenu.OnClosed += HandleClosed;
        }

        private void OnDisable()
        {
            pauseMenu.OnClosed -= HandleClosed;
        }

        private void Update()
        {
            if (UIState.BlocksGameplay || pauseMenu.IsOpen) return;

            if (UIInput.TryConsumePause())
            {
                pauseMenu.Open();
                if (freezeTime) Time.timeScale = 0f;
            }
        }

        private void HandleClosed()
        {
            if (freezeTime) Time.timeScale = 1f;
        }
    }
}
