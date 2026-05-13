using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Lingo.Core
{
    [DisallowMultipleComponent]
    public class SpriteSequencePlayer : MonoBehaviour
    {
        [SerializeField] private Sprite[] frames;
        [SerializeField, Min(0.1f)] private float fps = 24f;
        [SerializeField] private bool loop = true;
        [SerializeField] private bool playOnEnable = true;

        public event Action OnSequenceComplete;

        private Image _image;
        private SpriteRenderer _renderer;
        private Coroutine _co;

        public Sprite[] Frames { get => frames; set => frames = value; }
        public float Fps { get => fps; set => fps = Mathf.Max(0.1f, value); }
        public bool Loop { get => loop; set => loop = value; }

        private void Awake()
        {
            _image = GetComponent<Image>();
            _renderer = GetComponent<SpriteRenderer>();
        }

        private void OnEnable() { if (playOnEnable) Play(); }
        private void OnDisable() { Stop(); }

        public void Play()
        {
            if (frames == null || frames.Length == 0) return;
            Stop();
            _co = StartCoroutine(PlayCoroutine());
        }

        public void Stop()
        {
            if (_co != null) { StopCoroutine(_co); _co = null; }
        }

        private IEnumerator PlayCoroutine()
        {
            var wait = new WaitForSeconds(1f / fps);
            do
            {
                for (int i = 0; i < frames.Length; i++)
                {
                    SetFrame(frames[i]);
                    yield return wait;
                }
            } while (loop);
            OnSequenceComplete?.Invoke();
            _co = null;
        }

        private void SetFrame(Sprite s)
        {
            if (_image != null) _image.sprite = s;
            else if (_renderer != null) _renderer.sprite = s;
        }
    }
}
