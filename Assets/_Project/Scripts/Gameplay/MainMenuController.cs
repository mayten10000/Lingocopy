using UnityEngine;
using Lingo.Data;

namespace Lingo.Gameplay
{
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private GameCard cardPrefab;
        [SerializeField] private Transform contentParent;
        [SerializeField] private GameDefinition[] games;

        private void Start()
        {
            if (cardPrefab == null || contentParent == null) return;
            foreach (var def in games)
            {
                if (def == null) continue;
                var card = Instantiate(cardPrefab, contentParent);
                card.Bind(def);
            }
        }
    }
}
