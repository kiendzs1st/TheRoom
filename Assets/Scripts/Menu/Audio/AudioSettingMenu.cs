using Audio;
using UnityEngine;
using UnityEngine.UI;

namespace Menu
{
    public class AudioSettingMenu : MonoBehaviour
    {
        [Header("Audio Setting Utilities")]
        [SerializeField] private Slider m_masterVolumeSlider;
        [SerializeField] private Slider m_musicVolumeSlider;
        [SerializeField] private Slider m_sfxVolumeSlider;
        [SerializeField] private Toggle m_muteToggle;

        private void Awake()
        {
            m_masterVolumeSlider.onValueChanged.RemoveAllListeners();
            m_musicVolumeSlider.onValueChanged.RemoveAllListeners();
            m_sfxVolumeSlider.onValueChanged.RemoveAllListeners();
            m_muteToggle.onValueChanged.RemoveAllListeners();
            
        }

        private void Start()
        {
            LoadUI();
            
            m_masterVolumeSlider.onValueChanged.AddListener(volume =>
            {
                AudioController.Instance.AdjustMasterVolume(volume);
            });

            m_musicVolumeSlider.onValueChanged.AddListener(volume =>
            {
                AudioController.Instance.AdjustMusicVolume(volume);
            });

            m_sfxVolumeSlider.onValueChanged.AddListener(volume =>
            {
                AudioController.Instance.AdjustSfxVolume(volume);
            });

            m_muteToggle.onValueChanged.AddListener(isMuted =>
            {
                AudioController.Instance.ToggleMute(isMuted);
            });
        }

        private void LoadUI()
        {
            var master = PlayerPrefs.GetFloat("MasterVolume", 1f);
            var music = PlayerPrefs.GetFloat("MusicVolume", 1f);
            var sfx = PlayerPrefs.GetFloat("SfxVolume", 1f);

            m_masterVolumeSlider.value = master;
            m_musicVolumeSlider.value = music;
            m_sfxVolumeSlider.value = sfx;
            
        }
    }
}