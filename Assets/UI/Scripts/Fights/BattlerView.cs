using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UniQuest.Contracts;

namespace UniQuest.UI
{
    // Le sprite d'un combattant à l'écran
    [RequireComponent(typeof(Image))]
    public class BattlerView : MonoBehaviour
    {
        [SerializeField] private int pixelScale = 3;
        [Tooltip("Échelle utilisée pour un ennemi évolué ou un boss")]
        [SerializeField] private int elitePixelScale = 4;
        [Tooltip("+1 si le combattant regarde vers la droite (joueur), -1 vers la gauche (ennemi)")]
        [SerializeField] private int facing = 1;
        [SerializeField] private float lungeDistance = 24f;
        [SerializeField] private float shakeDistance = 6f;
        [Tooltip("Retourne le sprite horizontalement (vue de côté : chaque camp regarde l'autre)")]
        [SerializeField] private bool mirror;
        [Tooltip("Équipe façon Final Fantasy : un perso KO reste au sol, grisé, au lieu de disparaître")]
        [SerializeField] private bool stayWhenKO;

        private Image image;
        private RectTransform rect;
        private Vector2 homePosition;
        private Vector2 basePosition;
        private bool initialized;

        public ICombatant Combatant { get; private set; }
        public RectTransform Rect { get { Init(); return rect; } }

        private void Init()
        {
            if (initialized) return;
            image = GetComponent<Image>();
            rect = (RectTransform)transform;
            homePosition = rect.anchoredPosition;
            basePosition = homePosition;
            image.preserveAspect = true;
            if (mirror) rect.localScale = new Vector3(-1f, 1f, 1f);
            initialized = true;
        }

        // Avance ou revient à sa place dans la formation
        public IEnumerator StepTo(Vector2 offset, float duration = 0.15f)
        {
            Init();
            Vector2 from = rect.anchoredPosition;
            basePosition = homePosition + offset;
            yield return Move(from, basePosition, duration);
        }

        // Change la place du combattant dans la formation
        public void SetHome(Vector2 position)
        {
            Init();
            homePosition = position;
            basePosition = position;
            rect.anchoredPosition = position;
        }

        // Taille des pixels
        public void SetScales(int normal, int elite)
        {
            pixelScale = normal;
            elitePixelScale = elite;
        }

        // Place sans animation
        public void PlaceAt(Vector2 offset)
        {
            Init();
            basePosition = homePosition + offset;
            rect.anchoredPosition = basePosition;
        }

        // Perso KO laissé au sol
        public void ShowDown(bool down)
        {
            Init();
            if (image.sprite == null) return;
            image.enabled = true;
            if (down)
            {
                image.color = new Color(0.45f, 0.42f, 0.5f, 0.75f);
            }
            else
            {
                image.color = Color.white;
            }
            // KO : couché sur le côté (dans l'autre sens s'il est en miroir)
            float angle = 0f;
            if (down)
            {
                angle = 80f;
                if (mirror)
                {
                    angle = -80f;
                }
            }
            rect.localEulerAngles = new Vector3(0f, 0f, angle);
        }

        public void Bind(ICombatant combatant, bool elite = false)
        {
            Init();
            StopAllCoroutines();
            Combatant = combatant;
            rect.anchoredPosition = basePosition;
            rect.localEulerAngles = Vector3.zero;
            image.color = Color.white;

            if (combatant != null)
            {
                image.sprite = combatant.BattleSprite;
            }
            else
            {
                image.sprite = null;
            }
            image.enabled = image.sprite != null;
            if (image.sprite == null) return;

            int scale;
            if (elite)
            {
                scale = elitePixelScale;
            }
            else
            {
                scale = pixelScale;
            }
            Vector2 size = image.sprite.rect.size;
            rect.sizeDelta = size * scale;
        }

        public IEnumerator Lunge()
        {
            Init();
            Vector2 forward = new Vector2(lungeDistance * facing, 0f);
            yield return Move(basePosition, basePosition + forward, 0.08f);
            yield return Move(basePosition + forward, basePosition, 0.12f);
        }

        public IEnumerator Hit()
        {
            Init();
            for (int i = 0; i < 6; i++)
            {
                if (i % 2 == 0)
                {
                    image.color = new Color(1f, 1f, 1f, 0.3f);
                }
                else
                {
                    image.color = Color.white;
                }
                float dir;
                if (i % 2 == 0)
                {
                    dir = 1f;
                }
                else
                {
                    dir = -1f;
                }
                rect.anchoredPosition = basePosition + new Vector2(shakeDistance * dir, 0f);
                yield return new WaitForSecondsRealtime(0.05f);
            }
            image.color = Color.white;
            rect.anchoredPosition = basePosition;
        }

        public IEnumerator Miss()
        {
            Init();
            Vector2 dodge = basePosition + new Vector2(-lungeDistance * facing * 0.6f, 0f);
            yield return Move(basePosition, dodge, 0.08f);
            yield return new WaitForSecondsRealtime(0.1f);
            yield return Move(dodge, basePosition, 0.12f);
        }

        public IEnumerator Faint()
        {
            Init();
            if (stayWhenKO)
            {
                yield return Hit();
                ShowDown(true);
                yield break;
            }
            Vector2 down = basePosition + new Vector2(0f, -40f);
            for (float t = 0f; t < 0.4f; t += Time.unscaledDeltaTime)
            {
                float k = t / 0.4f;
                rect.anchoredPosition = Vector2.Lerp(basePosition, down, k);
                image.color = new Color(1f, 1f, 1f, 1f - k);
                yield return null;
            }
            image.enabled = false;
            rect.anchoredPosition = basePosition;
        }

        private IEnumerator Move(Vector2 from, Vector2 to, float duration)
        {
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                Vector2 p = Vector2.Lerp(from, to, t / duration);
                rect.anchoredPosition = new Vector2(Mathf.Round(p.x), Mathf.Round(p.y));
                yield return null;
            }
            rect.anchoredPosition = to;
        }
    }
}
