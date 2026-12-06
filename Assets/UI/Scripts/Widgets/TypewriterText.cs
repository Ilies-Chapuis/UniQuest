using System.Collections;
using UnityEngine;
using TMPro;

namespace UniQuest.UI
{
    // Affiche un texte lettre par lettre
    [RequireComponent(typeof(TMP_Text))]
    public class TypewriterText : MonoBehaviour
    {
        [SerializeField] private float charactersPerSecond = 45f;
        [Tooltip("Pause supplémentaire après . ! ? (en secondes)")]
        [SerializeField] private float punctuationPause = 0.12f;
        [Tooltip("Optionnel : petit son joué toutes les N lettres")]
        [SerializeField] private AudioSource blipSource;
        [SerializeField] private int blipEveryNChars = 3;

        private TMP_Text text;
        private bool skipRequested;

        public bool IsPlaying { get; private set; }

        private void Awake()
        {
            text = GetComponent<TMP_Text>();
        }

        public IEnumerator Play(string content)
        {
            if (text == null) text = GetComponent<TMP_Text>();

            IsPlaying = true;
            skipRequested = false;
            text.text = content;
            text.maxVisibleCharacters = 0;
            text.ForceMeshUpdate();

            int total = text.textInfo.characterCount;
            float delay;
            if (charactersPerSecond > 0f)
            {
                delay = 1f / charactersPerSecond;
            }
            else
            {
                delay = 0f;
            }

            for (int i = 1; i <= total; i++)
            {
                if (skipRequested) break;

                text.maxVisibleCharacters = i;

                if (blipSource != null && blipEveryNChars > 0 && i % blipEveryNChars == 0)
                    blipSource.Play();

                char c = text.textInfo.characterInfo[i - 1].character;
                // Petite pause après la ponctuation
                float wait = delay;
                if (c == '.' || c == '!' || c == '?')
                {
                    wait += punctuationPause;
                }
                if (wait > 0f) yield return new WaitForSecondsRealtime(wait);
            }

            text.maxVisibleCharacters = int.MaxValue;
            IsPlaying = false;
        }

        public void Skip()
        {
            skipRequested = true;
        }

        public void ShowInstant(string content)
        {
            if (text == null) text = GetComponent<TMP_Text>();
            text.text = content;
            text.maxVisibleCharacters = int.MaxValue;
            IsPlaying = false;
        }
    }
}
