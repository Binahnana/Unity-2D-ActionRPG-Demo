using UnityEngine;

namespace Demo
{
    public class SoundManager : MonoBehaviour
    {public static SoundManager instance;
        public AudioSource BGM;
        public AudioSource SFX;
        public AudioClip[] BGMClips;
        private AudioClip currentBGM;
        public AudioClip[] SFXClips;

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
        void Start()
        {
            PlayBGM(0);
        }

        // Update is called once per frame
        void Update()
        {

        }
        public void PlayBGM (int index)
        {
            if(currentBGM != BGMClips[index])
            {
                BGM.clip = BGMClips[index];
                BGM.Play();
                currentBGM = BGMClips[index];
            }

        }
        public void PlaySFX(int index)
        {
            SFX.PlayOneShot(SFXClips[index]);
        }
        // 直接播放指定 Clip，新增动作音效不必再依赖易错的数组下标。
        public void PlaySFX(AudioClip clip)
        {
            if (clip == null || SFX == null) return;
            SFX.PlayOneShot(clip);
        }
        public void SetBGMVolume(float volume)
        {
            BGM.volume = volume;
        }
        public void SetSFXVolume(float volume)
        {
            SFX.volume = volume;
        }
        public void SetVolume(float BGMvolume, float SFXvolume)
        {
            SetBGMVolume(BGMvolume);
            SetSFXVolume(SFXvolume);
        }
    }
}
