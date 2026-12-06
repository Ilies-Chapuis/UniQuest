using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using UniQuest.Contracts;

namespace UniQuest.UI
{
    // Une ligne "membre de l'équipe"
    [RequireComponent(typeof(Button))]
    public class PartyMemberButton : MonoBehaviour, ISelectHandler
    {
        [SerializeField] private TMP_Text nameText;
        [Tooltip("Ex. \"Niv. 5 · Alchimie\" ou \"KO\"")]
        [SerializeField] private TMP_Text infoText;
        [SerializeField] private StatBar hpBar;
        [Tooltip("Optionnel : petite icône du perso")]
        [SerializeField] private Image icon;
        [Tooltip("Optionnel : marqueur \"au combat\"")]
        [SerializeField] private GameObject activeMarker;

        private Button button;
        private MenuButton menuButton;

        public ICombatant Member { get; private set; }
        public Button Button
        {
            get { return button; }
        }

        public event Action<ICombatant> OnChosen;
        public event Action<ICombatant> OnHighlighted;

        private void Awake()
        {
            if (button != null) return;
            button = GetComponent<Button>();
            menuButton = GetComponent<MenuButton>();
            button.onClick.AddListener(() => OnChosen?.Invoke(Member));
        }

        public void Setup(ICombatant member, bool selectable, bool isActive = false)
        {
            if (button == null) Awake();
            Member = member;

            nameText.text = member.Name;
            if (infoText != null)
                {
                    if (member.IsKO)
                    {
                        infoText.text = "KO";
                    }
                    else
                    {
                        infoText.text = $"Niv. {member.Level} · {member.TypeName}";
                    }
                }
            if (hpBar != null) hpBar.SetValue(member.CurrentHP, member.MaxHP, instant: true);
            if (icon != null)
            {
                if (member.Portrait != null)
                {
                    icon.sprite = member.Portrait;
                }
                else
                {
                    icon.sprite = member.BattleSprite;
                }
                icon.enabled = icon.sprite != null;
                icon.preserveAspect = true;
            }
            if (activeMarker != null) activeMarker.SetActive(isActive);

            if (menuButton != null) menuButton.SetInteractable(selectable);
            else button.interactable = selectable;
        }

        public void OnSelect(BaseEventData eventData)
        {
            OnHighlighted?.Invoke(Member);
        }
    }
}
