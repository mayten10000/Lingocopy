using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Lingo.Gameplay
{
    public class SplashController : MonoBehaviour
    {
        [SerializeField] private string nextSceneName = "MainMenu";
        [SerializeField, Min(0f)] private float minDisplaySeconds = 2.5f;
        [SerializeField, Min(0f)] private float autoAdvanceAfter = 4f;
        [SerializeField] private Button skipButton;

        private bool _advancing;
        private float _shownAt;

        private void Start()
        {
            _shownAt = Time.time;
            if (skipButton != null) skipButton.onClick.AddListener(OnSkip);
            if (autoAdvanceAfter > 0f) StartCoroutine(AutoAdvance());
        }

        private IEnumerator AutoAdvance()
        {
            yield return new WaitForSeconds(autoAdvanceAfter);
            Advance();
        }

        private void OnSkip()
        {
            if (Time.time - _shownAt < minDisplaySeconds) return;
            Advance();
        }

        private void Advance()
        {
            if (_advancing) return;
            _advancing = true;
            SceneManager.LoadScene(nextSceneName, LoadSceneMode.Single);
        }
    }
}
