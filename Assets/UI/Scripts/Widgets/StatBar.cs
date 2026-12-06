using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace UniQuest.UI
{
    // Barre générique
    public class StatBar : MonoBehaviour
    {
        public enum BarKind { Health, Mana, Experience, Custom }

        [Header("Références")]
        [SerializeField] private Image fill;
        [Tooltip("Optionnel : traînée qui rattrape la barre en retard (effet de dégâts)")]
        [SerializeField] private Image trail;
        [Tooltip("Optionnel : affiche \"72/90\"")]
        [SerializeField] private TMP_Text valueText;

        [Header("Apparence")]
        [SerializeField] private BarKind kind = BarKind.Health;
        [Tooltip("Optionnel : si vide, les couleurs ci-dessous sont utilisées")]
        [SerializeField] private UITheme theme;
        [SerializeField] private Color customColor = Color.white;
        [SerializeField, Range(0f, 1f)] private float lowThreshold = 0.3f;

        [Header("Animation")]
        [Tooltip("Fraction de barre parcourue par seconde")]
        [SerializeField] private float animationSpeed = 1.5f;
        [Tooltip("Délai avant que la traînée rattrape la barre")]
        [SerializeField] private float trailDelay = 0.4f;

        private float targetFill = 1f;
        private float trailTimer;

        public bool IsAnimating
        {
            get { return fill != null &&
            (!Mathf.Approximately(fill.fillAmount, targetFill) ||
             (trail != null && !Mathf.Approximately(trail.fillAmount, targetFill))); }
        }

        // Met à jour la barre
        public void SetValue(int current, int max, bool instant = false)
        {
            if (fill == null) return;

            float previous = targetFill;
            if (max > 0)
            {
                targetFill = Mathf.Clamp01((float)current / max);
            }
            else
            {
                targetFill = 0f;
            }

            if (instant)
            {
                fill.fillAmount = targetFill;
                if (trail != null) trail.fillAmount = targetFill;
            }
            else if (targetFill < previous)
            {
                trailTimer = trailDelay;
            }

            if (valueText != null)
                valueText.text = $"{Mathf.Max(0, current)}/{max}";

            fill.color = ResolveColor();
        }

        private Color ResolveColor()
        {
            bool low = targetFill <= lowThreshold;
            switch (kind)
            {
                case BarKind.Health:
                    if (theme != null) {
                        if (low)
                        {
                            return theme.hpLow;
                        }
                        else
                        {
                            return theme.hp;
                        }
                    }
                    if (low)
                    {
                        return new Color32(0xE8, 0x87, 0x3A, 0xFF);
                    }
                    else
                    {
                        return new Color32(0xC8, 0x42, 0x3F, 0xFF);
                    }
                case BarKind.Mana:
                    if (theme != null)
                    {
                        return theme.mp;
                    }
                    else
                    {
                        return (Color)new Color32(0x4A, 0x74, 0xD6, 0xFF);
                    }
                case BarKind.Experience:
                    if (theme != null)
                    {
                        return theme.xp;
                    }
                    else
                    {
                        return (Color)new Color32(0xC9, 0xB8, 0xA6, 0xFF);
                    }
                default:
                    return customColor;
            }
        }

        private void Update()
        {
            if (fill == null) return;
            float step = animationSpeed * Time.unscaledDeltaTime;

            if (trail == null)
            {
                fill.fillAmount = Mathf.MoveTowards(fill.fillAmount, targetFill, step);
                return;
            }

            if (fill.fillAmount > targetFill) fill.fillAmount = targetFill;
            else fill.fillAmount = Mathf.MoveTowards(fill.fillAmount, targetFill, step);

            if (trail.fillAmount < targetFill)
            {
                trail.fillAmount = targetFill;
            }
            else if (trail.fillAmount > targetFill)
            {
                if (trailTimer > 0f) trailTimer -= Time.unscaledDeltaTime;
                else trail.fillAmount = Mathf.MoveTowards(trail.fillAmount, targetFill, step);
            }
        }
    }
}
