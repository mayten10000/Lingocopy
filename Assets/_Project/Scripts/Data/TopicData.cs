using System.Collections.Generic;
using UnityEngine;

namespace Lingo.Data
{
    [CreateAssetMenu(fileName = "TopicData", menuName = "Lingo/Topic Data", order = 0)]
    public class TopicData : ScriptableObject
    {
        public string TopicId;
        public string DisplayNameRu;
        public Sprite Icon;
        public List<WordData> Words = new();
        public List<string> SceneNames = new();
    }
}
