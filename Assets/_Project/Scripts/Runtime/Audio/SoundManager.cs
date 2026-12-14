using UnityEngine;

namespace Demo
{
    public class SoundManager : MonoBehaviour
    {
        public static SoundManager instance;
        public AudioSource BGM;
        public AudioSource SFX;
        public AudioClip[] BGMClips;
        private AudioClip currentBGM;
        public AudioClip[] SFXClips;

        private const int SfxPoolSize = 6;
        private AudioSource[] sfxPool;
        private int sfxPoolIndex;
        private AudioSource loopSfxSource;
        private float loopSfxVolumeScale = 1f;

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
                InitSfxPool();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void InitSfxPool()
        {
            sfxPool = new AudioSource[SfxPoolSize];
            float baseVol = SFX != null ? SFX.volume : 1f;
            for (int i = 0; i < SfxPoolSize; i++)
            {
                var go = new GameObject("SFX_Channel_" + i);
                go.transform.SetParent(transform, false);
                var src = go.AddComponent<AudioSource>();
                src.playOnAwake = false;
                src.loop = false;
                src.spatialBlend = 0f;
                src.volume = baseVol;
                if (SFX != null) src.outputAudioMixerGroup = SFX.outputAudioMixerGroup;
                sfxPool[i] = src;
            }

            var loopGo = new GameObject("SFX_LoopChannel");
            loopGo.transform.SetParent(transform, false);
            loopSfxSource = loopGo.AddComponent<AudioSource>();
            loopSfxSource.playOnAwake = false;
            loopSfxSource.loop = true;
            loopSfxSource.spatialBlend = 0f;
            loopSfxSource.volume = baseVol;
            if (SFX != null) loopSfxSource.outputAudioMixerGroup = SFX.outputAudioMixerGroup;
        }

        void Start()
        {
            PlayBGM(0);
        }

        public void PlayBGM(int index)
        {
            if (BGM == null || BGMClips == null || index < 0 || index >= BGMClips.Length) return;
            AudioClip clip = BGMClips[index];
            if (clip == null) return;
            if (currentBGM != clip)
            {
                BGM.clip = clip;
                BGM.Play();
                currentBGM = clip;
            }
        }

        public void PlaySFX(int index)
        {
            if (SFXClips == null || index < 0 || index >= SFXClips.Length) return;
            PlaySFX(SFXClips[index]);
        }

        // 直接播放指定 Clip，新增动作音效不必再依赖易错的数组下标。
        public void PlaySFX(AudioClip clip)
        {
            PlaySFX(clip, 1f, 1f, 1f);
        }

        // 支持音量缩放与音高随机化，使用独立池化音源避免改 pitch 干扰正在播放的其他音效。
        public void PlaySFX(AudioClip clip, float volumeScale, float pitchMin, float pitchMax)
        {
            if (clip == null) return;
            float baseVol = SFX != null ? SFX.volume : 1f;
            float finalVol = Mathf.Clamp01(baseVol * volumeScale);
            if (sfxPool != null && sfxPool.Length > 0)
            {
                AudioSource src = sfxPool[sfxPoolIndex];
                sfxPoolIndex = (sfxPoolIndex + 1) % sfxPool.Length;
                if (src != null)
                {
                    src.pitch = Mathf.Approximately(pitchMin, pitchMax) ? pitchMin : Random.Range(pitchMin, pitchMax);
                    src.volume = baseVol;
                    src.PlayOneShot(clip, Mathf.Clamp01(volumeScale));
                    return;
                }
            }
            if (SFX != null)
            {
                SFX.PlayOneShot(clip, Mathf.Clamp01(volumeScale));
            }
        }

        public void PlayLoopSFX(AudioClip clip, float volumeScale = 1f)
        {
            if (clip == null)
            {
                StopLoopSFX();
                return;
            }
            if (loopSfxSource == null) return;

            loopSfxVolumeScale = Mathf.Clamp01(volumeScale);
            float baseVol = SFX != null ? SFX.volume : 1f;
            float targetVol = Mathf.Clamp01(baseVol * loopSfxVolumeScale);

            if (loopSfxSource.clip == clip && loopSfxSource.isPlaying)
            {
                loopSfxSource.volume = targetVol;
                return;
            }

            loopSfxSource.clip = clip;
            loopSfxSource.volume = targetVol;
            loopSfxSource.Play();
        }

        public void StopLoopSFX(AudioClip expectedClip = null)
        {
            if (loopSfxSource == null) return;
            if (expectedClip != null && loopSfxSource.clip != expectedClip) return;
            if (loopSfxSource.isPlaying) loopSfxSource.Stop();
            loopSfxSource.clip = null;
        }

        public void SetBGMVolume(float volume)
        {
            if (BGM != null) BGM.volume = volume;
        }

        public void SetSFXVolume(float volume)
        {
            if (SFX != null) SFX.volume = volume;
            if (sfxPool != null)
            {
                for (int i = 0; i < sfxPool.Length; i++)
                {
                    if (sfxPool[i] != null) sfxPool[i].volume = volume;
                }
            }
            if (loopSfxSource != null)
            {
                loopSfxSource.volume = Mathf.Clamp01(volume * loopSfxVolumeScale);
            }
        }

        public void SetVolume(float BGMvolume, float SFXvolume)
        {
            SetBGMVolume(BGMvolume);
            SetSFXVolume(SFXvolume);
        }
    }
}
