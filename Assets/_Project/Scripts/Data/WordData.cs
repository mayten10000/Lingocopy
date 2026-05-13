using UnityEngine;

namespace Lingo.Data
{
    [CreateAssetMenu(fileName = "WordData", menuName = "Lingo/Word Data", order = 1)]
    public class WordData : ScriptableObject
    {
        public string WordId;
        public string TextRu;
        public Sprite Illustration;
        public AudioClip Pronunciation;
    }
}
