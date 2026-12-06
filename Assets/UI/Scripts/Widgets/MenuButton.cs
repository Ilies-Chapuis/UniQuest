using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

namespace UniQuest.UI
{
    // Bouton de menu (survol, sélection)
    [RequireComponent(typeof(Selectable))]
    public class MenuButton : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler, ISubmitHandler, IPointerClickHandler
    {
        [SerializeField] private UITheme theme;
        [Tooltip("Textes recolorés (le libellé, le coût en PM...)")]
        [SerializeField] private TMP_Text[] labels;
        [Tooltip("Optionnel : fond affiché seulement quand le bouton est sélectionné")]
        [SerializeField] private Graphic selectedBackground;
        [Tooltip("Optionnel : contour affiché seulement quand le bouton est sélectionné")]
        [SerializeField] private Graphic selectedOutline;

        private Selectable selectable;
        private bool isSelected;

        private void Awake()
        {
            selectable = GetComponent<Selectable>();
            selectable.transition = Selectable.Transition.None;
        }

        private void OnEnable()
        {
            Refresh();
        }

        public void OnSelect(BaseEventData eventData) { isSelected = true; Refresh(); }
        public void OnDeselect(BaseEventData eventData) { isSelected = false; Refresh(); }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (selectable != null && selectable.interactable && EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(gameObject);
        }

        // Entrée consommée
        public void OnSubmit(BaseEventData eventData)
        {
            UIInput.MarkConfirmUsed();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            UIInput.MarkConfirmUsed();
        }

        // Active / grise le bouton
        public void SetInteractable(bool value)
        {
            if (selectable == null) selectable = GetComponent<Selectable>();
            selectable.interactable = value;
            Refresh();
        }

        public void Refresh()
        {
            if (selectable == null) selectable = GetComponent<Selectable>();
            bool enabled = selectable.interactable;

            Color text;
            if (theme != null)
            {
                text = theme.text;
            }
            else
            {
                text = (Color)new Color32(0xEC, 0xE0, 0xCF, 0xFF);
            }
            Color accent;
            if (theme != null)
            {
                accent = theme.accent;
            }
            else
            {
                accent = (Color)new Color32(0xE8, 0xB5, 0x4A, 0xFF);
            }
            Color disabled;
            if (theme != null)
            {
                disabled = theme.textDisabled;
            }
            else
            {
                disabled = (Color)new Color32(0x8F, 0x84, 0x8A, 0xFF);
            }

            Color c;
            if (!enabled)
            {
                c = disabled;
            }
            else
            {
                if (isSelected)
                {
                    c = accent;
                }
                else
                {
                    c = text;
                }
            }
            if (labels != null)
                foreach (var l in labels)
                    if (l != null) l.color = c;

            if (selectedBackground != null) selectedBackground.enabled = isSelected;
            if (selectedOutline != null)
            {
                selectedOutline.enabled = isSelected;
                selectedOutline.color = accent;
            }
        }
    }
}
