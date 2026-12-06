using UnityEngine;
using TMPro;
using UniQuest.Contracts;

namespace UniQuest.UI
{
    // Ligne d'attaque en lecture seule dans le menu équipe
    public class AttackRow : MonoBehaviour
    {
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text infoText;
        [SerializeField] private UITheme theme;

        public void Setup(IAttackInfo attack, int ownerLevel)
        {
            bool unlocked = attack.UnlockLevel <= ownerLevel;
            if (unlocked)
            {
                nameText.text = attack.Name;
                if (attack.ManaCost > 0)
                {
                    infoText.text = $"{attack.TypeName} · {attack.ManaCost} PM";
                }
                else
                {
                    infoText.text = attack.TypeName;
                }
            }
            else
            {
                nameText.text = "???";
                infoText.text = $"Débloquée au niv. {attack.UnlockLevel}";
            }

            Color muted;
            if (theme != null)
            {
                muted = theme.textMuted;
            }
            else
            {
                muted = (Color)new Color32(0xC4, 0xB6, 0xA4, 0xFF);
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
            Color text;
            if (theme != null)
            {
                text = theme.text;
            }
            else
            {
                text = (Color)new Color32(0xEC, 0xE0, 0xCF, 0xFF);
            }
            if (unlocked)
            {
                nameText.color = text;
            }
            else
            {
                nameText.color = disabled;
            }
            if (unlocked)
            {
                infoText.color = muted;
            }
            else
            {
                infoText.color = disabled;
            }
        }
    }
}
