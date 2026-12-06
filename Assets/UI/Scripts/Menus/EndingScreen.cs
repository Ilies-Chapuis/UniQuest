using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

namespace UniQuest.UI
{
    // L'écran de fin, après le boss final
    public class EndingScreen : MenuPanel
    {
        [SerializeField] private CanvasGroup fadeGroup;
        [SerializeField] private float fadeDuration = 1.5f;
        [SerializeField] private TypewriterText messageText;
        [SerializeField] private string message = "Le Nid est mort. Le pays respire.";
        [SerializeField] private TMP_Text summaryText;
        [SerializeField] private GameObject buttonsGroup;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private string mainMenuScene = "MainMenu";

        private bool listenersAdded;

        // summary : l'équipe et l'or, écrits par le jeu
        public void Show(string summary)
        {
            if (summaryText != null) summaryText.text = summary;
            Open();
        }

        protected override void HandleOpened()
        {
            closeOnCancel = false;
            if (!listenersAdded)
            {
                listenersAdded = true;
                continueButton.onClick.AddListener(Close);
                mainMenuButton.onClick.AddListener(BackToMenu);
            }
            UINavigation.Vertical(new Selectable[] { continueButton, mainMenuButton });
            firstSelected = continueButton;
            if (buttonsGroup != null) buttonsGroup.SetActive(false);
            StartCoroutine(Sequence());
        }

        // Fondu, message, puis les boutons
        private IEnumerator Sequence()
        {
            if (fadeGroup != null)
            {
                for (float t = 0f; t < fadeDuration; t += Time.unscaledDeltaTime)
                {
                    fadeGroup.alpha = t / fadeDuration;
                    yield return null;
                }
                fadeGroup.alpha = 1f;
            }
            if (messageText != null) yield return messageText.Play(message);
            if (buttonsGroup != null) buttonsGroup.SetActive(true);
            SelectDefault();
        }

        private void BackToMenu()
        {
            MenuPanel.CloseAll();
            UIState.Reset();
            SceneManager.LoadScene(mainMenuScene);
        }
    }
}
