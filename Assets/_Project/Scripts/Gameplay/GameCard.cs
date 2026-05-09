using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Lingo.Data;

namespace Lingo.Gameplay
{
    public class GameCard : MonoBehaviour
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private Button button;

        private GameDefinition _definition;

        public void Bind(GameDefinition def)
        {
            _definition = def;
            if (titleText != null) titleText.text = def.TitleRu;
            if (iconImage != null && def.Icon != null) iconImage.sprite = def.Icon;
            if (button != null)
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(OnClick); 
            }
        }

        private void OnClick()
        {
            if (_definition == null || string.IsNullOrEmpty(_definition.SceneName)) return;
            SceneManager.LoadScene(_definition.SceneName, LoadSceneMode.Single);
        }
    }
}
