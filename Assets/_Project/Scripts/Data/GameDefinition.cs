using UnityEngine;

namespace Lingo.Data
{
    [CreateAssetMenu(fileName = "GameDefinition", menuName = "Lingo/Game Definition", order = 10)]
    public class GameDefinition : ScriptableObject
    {
        public string GameId;
        public string TitleRu;
        public Sprite Icon;
        public string SceneName;
    }
}
