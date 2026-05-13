using UnityEngine;

namespace Lingo.Core
{
    public class AudioManager : Singleton<AudioManager>
    {
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;

        [Range(0f, 1f)] public float MusicVolume = 1f;
        [Range(0f, 1f)] public float SfxVolume = 1f;

        protected override void Awake()
        {
            base.Awake();
            if (musicSource == null) musicSource = gameObject.AddComponent<AudioSource>();
            if (sfxSource == null) sfxSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
            sfxSource.playOnAwake = false;
            ApplyVolumes();
        }

        public void PlayMusic(AudioClip clip, bool restartIfSame = false)
        {
            if (clip == null) return;
            if (!restartIfSame && musicSource.clip == clip && musicSource.isPlaying) return;
            musicSource.clip = clip;
            musicSource.Play();
        }

        public void StopMusic() => musicSource.Stop();

        public void PlaySfx(AudioClip clip)
        {
            if (clip == null) return;
            sfxSource.PlayOneShot(clip, SfxVolume);
        }

        public void SetMusicVolume(float v) { MusicVolume = Mathf.Clamp01(v); ApplyVolumes(); }
        public void SetSfxVolume(float v)   { SfxVolume   = Mathf.Clamp01(v); ApplyVolumes(); }

        private void ApplyVolumes()
        {
            musicSource.volume = MusicVolume;
            sfxSource.volume = SfxVolume;
        }
    }
}
