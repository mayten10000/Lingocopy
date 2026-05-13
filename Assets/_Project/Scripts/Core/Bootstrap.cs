using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lingo.Core
{
    public class Bootstrap : MonoBehaviour
    {
        [SerializeField] private string firstSceneName = "Splash";
        [SerializeField] private bool loadFirstScene = true;

        private void Start()
        {
            if (GameManager.Instance == null) Debug.LogWarning("[Bootstrap] GameManager not found in scene.");
            if (AudioManager.Instance == null) Debug.LogWarning("[Bootstrap] AudioManager not found in scene.");
            if (SaveSystem.Instance == null)   Debug.LogWarning("[Bootstrap] SaveSystem not found in scene.");

            if (loadFirstScene && !string.IsNullOrEmpty(firstSceneName))
                SceneManager.LoadScene(firstSceneName, LoadSceneMode.Single);
        }
    }
}
