using UnityEngine;

namespace Lingo.Data
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Lingo/Game Config", order = 99)]
    public class GameConfig : ScriptableObject
    {
        [Header("Targets")]
        public int TargetFps = 60;
        public bool LandscapeOnly = true;

        [Header("Audio")]
        [Range(0f, 1f)] public float DefaultMusicVolume = 0.7f;
        [Range(0f, 1f)] public float DefaultSfxVolume = 1f;

        [Header("Scene Names")]
        public string BootstrapScene = "Bootstrap";
        public string MenuScene = "Menu";
    }
}
