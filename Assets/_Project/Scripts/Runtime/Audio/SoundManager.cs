using System.Collections;
using Demo.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Demo
{
    public enum BgmType { Menu = 0, Normal = 1, BossBattle = 2 }
    public class SoundManager : MonoBehaviour
    {
        public static SoundManager instance;
        public AudioSource BGM;
        public AudioSource SFX;
        public AudioClip[] BGMClips;
        public AudioClip[] SFXClips;
        [SerializeField] private float bgmFadeDuration = 0.45f;
        private const int SfxPoolSize = 6;
        private AudioClip currentBGM, targetBGM;
        private float bgmTargetVolume = 0.2f, bgmFadeFactor = 1f;
        private Coroutine bgmFadeCoroutine;
        private AudioSource[] sfxPool;
        private int sfxPoolIndex;
        private AudioSource loopSfxSource;
        private float loopSfxVolumeScale = 1f;
        public float BGMVolume => bgmTargetVolume;
        public float SFXVolume => SFX != null ? SFX.volume : 1f;
        private void Awake()
        {
            if (instance != null) { Destroy(gameObject); return; }
            instance = this;
            DontDestroyOnLoad(gameObject);
            if (BGM != null) { BGM.loop = true; bgmTargetVolume = BGM.volume; }
            InitSfxPool();
            SceneManager.sceneLoaded += OnSceneLoaded;
            EventCenter.Subscribe<BossBattleStartedEvent>(OnBossBattleStarted);
            EventCenter.Subscribe<BossDefeatedEvent>(OnBossDefeated);
            EventCenter.Subscribe<PlayerDeadEvent>(OnPlayerDead);
        }
        private void OnDestroy()
        {
            if (instance != this) return;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            EventCenter.Unsubscribe<BossBattleStartedEvent>(OnBossBattleStarted);
            EventCenter.Unsubscribe<BossDefeatedEvent>(OnBossDefeated);
            EventCenter.Unsubscribe<PlayerDeadEvent>(OnPlayerDead);
            if (bgmFadeCoroutine != null) { StopCoroutine(bgmFadeCoroutine); bgmFadeCoroutine = null; }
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
            StopLoopSFX();
            if (scene.buildIndex == 0) PlayBGM(BgmType.Menu);
            else PlayBGM(BgmType.Normal);
        }
        private void OnBossBattleStarted(BossBattleStartedEvent evt) => PlayBGM(BgmType.BossBattle);
        private void OnBossDefeated(BossDefeatedEvent evt) => PlayBGM(BgmType.Normal);
        private void OnPlayerDead(PlayerDeadEvent evt) { StopLoopSFX(); StopBGM(bgmFadeDuration); }
        public void PlayBGM(BgmType type, float fadeDuration = -1f) => PlayBGM((int)type, fadeDuration);
        public void PlayBGM(int index) => PlayBGM(index, -1f);
        public void PlayBGM(int index, float fadeDuration)
        {
            if (BGM == null || BGMClips == null || index < 0 || index >= BGMClips.Length) return;
            AudioClip clip = BGMClips[index];
            if (clip == null) return;
            if (targetBGM == clip && (BGM.isPlaying || bgmFadeCoroutine != null)) return;
            targetBGM = clip;
            if (bgmFadeCoroutine != null) { StopCoroutine(bgmFadeCoroutine); bgmFadeCoroutine = null; }
            float duration = fadeDuration < 0f ? bgmFadeDuration : fadeDuration;
            if (duration <= 0f || (!BGM.isPlaying && currentBGM == null))
            {
                bgmFadeFactor = 1f; BGM.clip = clip; BGM.loop = true; BGM.volume = bgmTargetVolume; BGM.Play(); currentBGM = clip;
                return;
            }
            bgmFadeCoroutine = StartCoroutine(FadeSwitchBGMRoutine(clip, duration));
        }
        private IEnumerator FadeSwitchBGMRoutine(AudioClip nextClip, float duration)
        {
            float half = Mathf.Max(0.01f, duration * 0.5f);
            if (BGM != null && BGM.isPlaying)
            {
                float start = bgmFadeFactor, elapsed = 0f;
                while (elapsed < half)
                {
                    elapsed += Time.unscaledDeltaTime;
                    bgmFadeFactor = Mathf.Lerp(start, 0f, elapsed / half);
                    if (BGM != null) BGM.volume = bgmTargetVolume * bgmFadeFactor;
                    yield return null;
                }
            }
            if (BGM != null)
            {
                BGM.Stop(); BGM.clip = nextClip; BGM.loop = true; currentBGM = nextClip;
                bgmFadeFactor = 0f; BGM.volume = 0f; BGM.Play();
                float elapsed = 0f;
                while (elapsed < half)
                {
                    elapsed += Time.unscaledDeltaTime;
                    bgmFadeFactor = Mathf.Lerp(0f, 1f, elapsed / half);
                    BGM.volume = bgmTargetVolume * bgmFadeFactor;
                    yield return null;
                }
                bgmFadeFactor = 1f; BGM.volume = bgmTargetVolume;
            }
            bgmFadeCoroutine = null;
        }
        public void StopBGM() => StopBGM(0f);
        public void StopBGM(float fadeDuration)
        {
            targetBGM = null;
            if (bgmFadeCoroutine != null) { StopCoroutine(bgmFadeCoroutine); bgmFadeCoroutine = null; }
            if (BGM == null || !BGM.isPlaying)
            {
                currentBGM = null; bgmFadeFactor = 1f;
                if (BGM != null) BGM.volume = bgmTargetVolume;
                return;
            }
            if (fadeDuration <= 0f)
            {
                BGM.Stop(); BGM.clip = null; currentBGM = null; bgmFadeFactor = 1f; BGM.volume = bgmTargetVolume;
                return;
            }
            bgmFadeCoroutine = StartCoroutine(FadeOutStopBGMRoutine(fadeDuration));
        }
        private IEnumerator FadeOutStopBGMRoutine(float duration)
        {
            float start = bgmFadeFactor, elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                bgmFadeFactor = Mathf.Lerp(start, 0f, elapsed / duration);
                if (BGM != null) BGM.volume = bgmTargetVolume * bgmFadeFactor;
                yield return null;
            }
            if (BGM != null) { BGM.Stop(); BGM.clip = null; BGM.volume = bgmTargetVolume; }
            currentBGM = null; bgmFadeFactor = 1f; bgmFadeCoroutine = null;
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
        public void SetBGMVolume(float volume)
        {
            bgmTargetVolume = Mathf.Clamp01(volume);
            if (BGM != null) BGM.volume = bgmTargetVolume * bgmFadeFactor;
        }
        public void SetSFXVolume(float volume)
        {
            if (SFX != null) SFX.volume = volume;
            if (sfxPool != null) foreach (AudioSource src in sfxPool) if (src != null) src.volume = volume;
            if (loopSfxSource != null) loopSfxSource.volume = Mathf.Clamp01(volume * loopSfxVolumeScale);
        }
        public void SetVolume(float BGMvolume, float SFXvolume) { SetBGMVolume(BGMvolume); SetSFXVolume(SFXvolume); }
    }
}
