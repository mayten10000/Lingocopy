using UnityEngine;

namespace Lingo.Data
{
    [CreateAssetMenu(fileName = "LetterData", menuName = "Lingo/Letter Data", order = 2)]
    public class LetterData : ScriptableObject
    {
        public string Letter;
        public AudioClip Sound;
        public Sprite TraceTemplate;
    }
}
