using UnityEngine;
using UnityEngine.Audio;

namespace Audio
{
    public class AudioController : MonoBehaviour
    {
        [Header("Audio master mixer")]
        [SerializeField] private AudioMixer m_mixer;

        [Header("Output audio group")]
        [SerializeField] private AudioMixerGroup m_masterGroup;
        [SerializeField] private AudioMixerGroup m_musicGroup;
        [SerializeField] private AudioMixerGroup m_sfxGroup;

        public static AudioController Instance { get; private set; }

        private float m_masterVolume = 1f;
        private float m_musicVolume = 1f;
        private float m_sfxVolume = 1f;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            LoadVolume();
        }

        private void LoadVolume()
        {
            m_masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
            m_musicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
            m_sfxVolume = PlayerPrefs.GetFloat("SfxVolume", 1f);

            ApplyAllVolumes();
        }

        private void ApplyAllVolumes()
        {
            m_mixer.SetFloat("Master", ConvertToDb(m_masterVolume));
            m_mixer.SetFloat("Music", ConvertToDb(m_musicVolume));
            m_mixer.SetFloat("Sfx", ConvertToDb(m_sfxVolume));
        }

        private float ConvertToDb(float value)
        {
            return value > 0.0001f ? Mathf.Log10(value) * 20 : -80f;
        }

        public void AdjustMasterVolume(float volume)
        {
            m_masterVolume = volume;
            m_mixer.SetFloat("Master", ConvertToDb(volume));
            
            PlayerPrefs.SetFloat("MasterVolume", volume);
        }

        public void AdjustMusicVolume(float volume)
        {
            m_musicVolume = volume;
            m_mixer.SetFloat("Music", ConvertToDb(volume));
            PlayerPrefs.SetFloat("MusicVolume", volume);
        }

        public void AdjustSfxVolume(float volume)
        {
            m_sfxVolume = volume;
            m_mixer.SetFloat("Sfx", ConvertToDb(volume));
            PlayerPrefs.SetFloat("SfxVolume", volume);
        }

        public void ToggleMute(bool isMuted)
        {
            if (isMuted)
            {
                m_mixer.SetFloat("Master", -80f);
            }
            else
            {
                m_mixer.SetFloat("Master", ConvertToDb(m_masterVolume));
            }
        }

        public void AddSourceToGroup(AudioSource source, AudioGroup group)
        {
            if (source == null)
            {
                Debug.LogWarning("AudioSource is null");
                return;
            }

            switch (group)
            {
                case AudioGroup.Music:
                    source.outputAudioMixerGroup = m_musicGroup;
                    break;

                case AudioGroup.Sfx:
                    source.outputAudioMixerGroup = m_sfxGroup;
                    break;

                default:
                    Debug.LogWarning($"Unhandled AudioGroup: {group}");
                    break;
            }
        }
    }

    public enum AudioGroup
    {
        Music,
        Sfx
    }
}