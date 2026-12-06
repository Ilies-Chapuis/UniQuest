using System.Collections;
using UnityEngine;
using TMPro;

namespace UniQuest.UI
{
    // Chiffres de dégâts
    public class DamagePopup : MonoBehaviour
    {
        [SerializeField] private TMP_Text template;
        [SerializeField] private float rise = 36f;
        [SerializeField] private float duration = 0.9f;

        public static readonly Color DamageColor = Color.white;
        public static readonly Color CriticalColor = new Color32(0xFF, 0xD8, 0x40, 0xFF);
        public static readonly Color HealColor = new Color32(0x70, 0xF0, 0x90, 0xFF);
        public static readonly Color MissColor = new Color32(0xB0, 0xB0, 0xC0, 0xFF);

        // Affiche un chiffre
        public void Show(RectTransform target, string text, Color color, bool big = false)
        {
            if (template == null || target == null) return;
            var label = Instantiate(template, template.transform.parent);
            label.gameObject.SetActive(true);
            label.text = text;
            label.color = color;
            if (big) label.fontSize = template.fontSize * 1.35f;

            var rt = (RectTransform)label.transform;
            Vector3 world = target.TransformPoint(new Vector3(0f, target.rect.height * 0.35f, 0f));
            rt.position = world;
            StartCoroutine(Animate(rt, label));
        }

        private IEnumerator Animate(RectTransform rt, TMP_Text label)
        {
            Vector2 start = rt.anchoredPosition;
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                float k = t / duration;
                float jump = Mathf.Sin(Mathf.Min(k * 3f, 1f) * Mathf.PI) * 10f;
                rt.anchoredPosition = start + new Vector2(0f, k * rise + jump);
                var c = label.color;
                if (k < 0.6f)
                {
                    c.a = 1f;
                }
                else
                {
                    c.a = 1f - (k - 0.6f) / 0.4f;
                }
                label.color = c;
                yield return null;
            }
            Destroy(label.gameObject);
        }
    }
}
