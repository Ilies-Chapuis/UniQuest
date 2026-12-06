using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace UniQuest.UI
{
    // Boîte de dialogue des PNJ
    public class DialogueBox : MenuPanel
    {
        [SerializeField] private TMP_Text speakerText;
        [Tooltip("Le cadre du nom, masqué quand il n'y a pas de nom (pancarte, narration)")]
        [SerializeField] private GameObject speakerFrame;
        [SerializeField] private TypewriterText lineText;
        [Tooltip("Le petit triangle qui clignote en bas à droite")]
        [SerializeField] private GameObject continueIndicator;
        [SerializeField] private float blinkInterval = 0.4f;

        private readonly Queue<string> lines = new Queue<string>();
        private Action onFinished;
        private Coroutine running;

        public bool IsBusy
        {
            get { return IsOpen; }
        }

        public void Show(string speaker, IEnumerable<string> dialogueLines, Action finished = null)
        {
            if (IsOpen) return;

            lines.Clear();
            foreach (var l in dialogueLines) lines.Enqueue(l);
            if (lines.Count == 0) { finished?.Invoke(); return; }

            onFinished = finished;
            closeOnCancel = false;

            bool hasSpeaker = !string.IsNullOrEmpty(speaker);
            if (speakerFrame != null) speakerFrame.SetActive(hasSpeaker);
            if (speakerText != null) speakerText.text = speaker;

            Open();
            running = StartCoroutine(Run());
        }

        // Raccourci pour une seule ligne
        public void Show(string speaker, string line, Action finished = null)
        {
            Show(speaker, new[] { line }, finished);
        }

        private IEnumerator Run()
        {
            while (lines.Count > 0)
            {
                if (continueIndicator != null) continueIndicator.SetActive(false);

                var typing = StartCoroutine(lineText.Play(lines.Dequeue()));
                yield return null;

                while (lineText.IsPlaying)
                {
                    if (UIInput.TryConsumeConfirm()) lineText.Skip();
                    yield return null;
                }
                StopCoroutine(typing);

                float t = 0f;
                yield return null;
                while (!UIInput.TryConsumeConfirm())
                {
                    t += Time.unscaledDeltaTime;
                    if (continueIndicator != null)
                        continueIndicator.SetActive(Mathf.FloorToInt(t / blinkInterval) % 2 == 0);
                    yield return null;
                }
            }

            running = null;
            var callback = onFinished;
            onFinished = null;
            Close();
            callback?.Invoke();
        }

        protected override void HandleClosing()
        {
            if (running != null) { StopCoroutine(running); running = null; }
        }
    }
}
