using Display;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Menu
{
    public class DisplaySettingMenu : MonoBehaviour
    {
        [Header("Display Utilities")]
        [SerializeField] private TMP_Dropdown m_resolutionDropDown;
        [SerializeField] private Toggle m_fullscreenToggle;
        [SerializeField] private Toggle m_vsyncToggle;
        [SerializeField] private TMP_Dropdown m_fpsDropdown;

        private void Awake()
        {
            InitDisplaySettingUtilities();
        }

        private void Start()
        {
            m_resolutionDropDown.onValueChanged.AddListener(index =>
            {
                DisplayController.Instance.SetResolution(index);
            });
            
            m_fpsDropdown.onValueChanged.AddListener(index =>
            {
                DisplayController.Instance.SetFramerate(index);
            });
            
            m_fullscreenToggle.onValueChanged.AddListener(isOn =>
            {
                DisplayController.Instance.ToggleFullScreen(isOn);
            });
            
            m_vsyncToggle.onValueChanged.AddListener(isOn =>
            {
                DisplayController.Instance.ToggleVSync(isOn);
            });
            
            FillFrameRateDropdown();
            FillResolutionDropdown();
        }

        private void InitDisplaySettingUtilities()
        {
            m_fpsDropdown.value = PlayerPrefs.GetInt("Framerate", 0);
            m_resolutionDropDown.value = PlayerPrefs.GetInt("Resolution", 0);
            m_fullscreenToggle.isOn = PlayerPrefs.GetInt("FullScreen", 1) == 1;
            m_vsyncToggle.isOn = PlayerPrefs.GetInt("VSync", 0) == 1;

            m_fpsDropdown.RefreshShownValue();
            m_resolutionDropDown.RefreshShownValue();
        }

        private void FillResolutionDropdown()
        {
            var resolutions = DisplayController.Instance.GetResolutionList();

            m_resolutionDropDown.ClearOptions();
            m_resolutionDropDown.AddOptions(resolutions);
        }
        
        private void FillFrameRateDropdown()
        {
            var frameRates = DisplayController.Instance.GetFramerateList();

            m_fpsDropdown.ClearOptions();
            m_fpsDropdown.AddOptions(frameRates);
        }
    }
}