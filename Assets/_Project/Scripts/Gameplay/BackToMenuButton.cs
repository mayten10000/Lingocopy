using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Lingo.Gameplay
{
    [RequireComponent(typeof(Button))]
    public class BackToMenuButton : MonoBehaviour
    {
        [SerializeField] private string menuSceneName = "MainMenu";

        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(() =>
                SceneManager.LoadScene(menuSceneName, LoadSceneMode.Single));
        }
    }
}
