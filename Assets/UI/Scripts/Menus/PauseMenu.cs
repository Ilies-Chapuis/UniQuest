using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace UniQuest.UI
{
    // Le menu pause
    public class PauseMenu : MenuPanel
    {
        [Header("Onglets")]
        [SerializeField] private Button teamTab;
        [SerializeField] private Button inventoryTab;
        [SerializeField] private Button saveTab;
        [SerializeField] private Button quitTab;

        [Header("Contenus")]
        [SerializeField] private TeamMenu teamMenu;
        [SerializeField] private InventoryMenu inventoryMenu;
        [SerializeField] private SaveMenu saveMenu;
        [SerializeField] private ConfirmPopup confirmPopup;

        [Header("Quitter")]
        [SerializeField] private string mainMenuScene = "MainMenu";

        private bool listenersAdded;

        protected override void HandleOpened()
        {
            if (!listenersAdded)
            {
                listenersAdded = true;
                teamTab.onClick.AddListener(() => teamMenu.Open());
                inventoryTab.onClick.AddListener(() => inventoryMenu.Open());
                saveTab.onClick.AddListener(() => saveMenu.OpenForSave());
                quitTab.onClick.AddListener(AskQuit);
            }

            UINavigation.Horizontal(new Selectable[] { teamTab, inventoryTab, saveTab, quitTab });
            if (firstSelected == null) firstSelected = teamTab;
        }

        protected override void HandleClosing()
        {
            teamMenu.Close();
            inventoryMenu.Close();
            saveMenu.Close();
        }

        private void AskQuit()
        {
            confirmPopup.Ask("Retourner au menu principal ? La progression non sauvegardée sera perdue.",
                yes: () =>
                {
                    MenuPanel.CloseAll();
                    UIState.Reset();
                    Time.timeScale = 1f;
                    SceneManager.LoadScene(mainMenuScene);
                },
                yesText: "Quitter", noText: "Rester");
        }
    }
}
