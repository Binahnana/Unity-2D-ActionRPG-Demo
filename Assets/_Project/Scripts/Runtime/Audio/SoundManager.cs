using UnityEngine;
using UnityEngine.SceneManagement;
namespace Demo
{
    public class SoundManager : MonoBehaviour
    {
        public static SoundManager instance;
        public AudioSource BGM;
        public AudioSource SFX;
        public AudioClip[] BGMClips;
        public AudioClip[] SFXClips;
        private const int SfxPoolSize = 6;
        private AudioClip currentBGM;
        private AudioSource[] sfxPool;
        private int sfxPoolIndex;
        private AudioSource loopSfxSource;
        private float loopSfxVolumeScale = 1f;
        private void Awake()
        {
            if (instance != null) { Destroy(gameObject); return; }
            instance = this;
            DontDestroyOnLoad(gameObject);
            InitSfxPool();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        private void OnDestroy()
        {
            if (instance != this) return;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            instance = null;
        }
        private void InitSfxPool()
        {
            sfxPool = new AudioSource[SfxPoolSize];
            float baseVol = SFX != null ? SFX.volume : 1f;
            for (int i = 0; i < SfxPoolSize; i++) sfxPool[i] = CreateSource("SFX_Channel_" + i, false, baseVol);
            loopSfxSource = CreateSource("SFX_LoopChannel", true, baseVol);
        }
        private AudioSource CreateSource(string name, bool loop, float volume)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(transform, false);
            AudioSource src = go.AddComponent<AudioSource>();
            src.playOnAwake = false; src.loop = loop; src.spatialBlend = 0f; src.volume = volume;
            if (SFX != null) src.outputAudioMixerGroup = SFX.outputAudioMixerGroup;
            return src;
        }
        private void Start() => UpdateBGMForScene(SceneManager.GetActiveScene());
        private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => UpdateBGMForScene(scene);
        private void UpdateBGMForScene(Scene scene)
        {
            if (scene.buildIndex == 0) { StopBGM(); StopLoopSFX(); }
            else PlayBGM(0);
        }
        public void PlayBGM(int index)
        {
            if (BGM == null || BGMClips == null || index < 0 || index >= BGMClips.Length) return;
            AudioClip clip = BGMClips[index];
            if (clip == null || (currentBGM == clip && BGM.isPlaying)) return;
            BGM.clip = clip; BGM.Play(); currentBGM = clip;
        }
        public void StopBGM()
        {
            if (BGM != null && BGM.isPlaying) BGM.Stop();
            currentBGM = null;
        }
        public void PlaySFX(int index)
        {
            if (SFXClips != null && index >= 0 && index < SFXClips.Length) PlaySFX(SFXClips[index]);
        }
        public void PlaySFX(AudioClip clip) => PlaySFX(clip, 1f, 1f, 1f);
        // 独立池化音源：改 pitch 不干扰其他正在播放的音效
        public void PlaySFX(AudioClip clip, float volumeScale, float pitchMin, float pitchMax)
        {
            if (clip == null) return;
            float baseVol = SFX != null ? SFX.volume : 1f;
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
            if (SFX != null) SFX.PlayOneShot(clip, Mathf.Clamp01(volumeScale));
        }
        public void PlayLoopSFX(AudioClip clip, float volumeScale = 1f)
        {
            if (clip == null) { StopLoopSFX(); return; }
            if (loopSfxSource == null) return;
            loopSfxVolumeScale = Mathf.Clamp01(volumeScale);
            float targetVol = Mathf.Clamp01((SFX != null ? SFX.volume : 1f) * loopSfxVolumeScale);
            if (loopSfxSource.clip == clip && loopSfxSource.isPlaying) { loopSfxSource.volume = targetVol; return; }
            loopSfxSource.clip = clip; loopSfxSource.volume = targetVol; loopSfxSource.Play();
        }
        public void StopLoopSFX(AudioClip expectedClip = null)
        {
            if (loopSfxSource == null || (expectedClip != null && loopSfxSource.clip != expectedClip)) return;
            if (loopSfxSource.isPlaying) loopSfxSource.Stop();
            loopSfxSource.clip = null;
        }
        public void SetBGMVolume(float volume) { if (BGM != null) BGM.volume = volume; }
        public void SetSFXVolume(float volume)
        {
            if (SFX != null) SFX.volume = volume;
            if (sfxPool != null) foreach (AudioSource src in sfxPool) if (src != null) src.volume = volume;
            if (loopSfxSource != null) loopSfxSource.volume = Mathf.Clamp01(volume * loopSfxVolumeScale);
        }
        public void SetVolume(float BGMvolume, float SFXvolume) { SetBGMVolume(BGMvolume); SetSFXVolume(SFXvolume); }
    }
}
