using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Menu
{
    public class PauseMenu : MonoBehaviour
    {
        [Header("Pause Menu Utilities")]
        [SerializeField] private Button m_resumeButton;
        [SerializeField] private Button m_settingsButton;
        [SerializeField] private Button m_mainMenuButton;
        [Header("Menus")]
        [SerializeField] private SettingMenu m_settingsMenu;
        [SerializeField] private WarningMenu m_warningMenu;
        [Header("PauseMenuBackground")]
        [SerializeField] private GameObject m_pauseMenuBackground;

        public event EventHandler OnResumeButtonPressed;
        
        private void Start()
        {
            m_resumeButton.onClick.AddListener((OnResumeButtonClick));
            m_settingsButton.onClick.AddListener((OnSettingsButtonClick));
            m_mainMenuButton.onClick.AddListener((OnMainMenuButtonClick));

            m_settingsMenu.OnBackToggle += SettingsMenuOnBackToggle;
            m_warningMenu.OnYesButtonPressed += WarningMenuOnYesButtonPressed;
            m_warningMenu.OnNoButtonPressed += WarningMenuOnNoButtonPressed;
            
            m_settingsMenu.gameObject.SetActive(false);
        }

        private void WarningMenuOnYesButtonPressed(object sender, EventArgs e)
        {
            SceneManager.LoadScene("Scenes/StartScene");
        }

        private void WarningMenuOnNoButtonPressed(object sender, EventArgs e)
        {
            ShowButtons();
            m_warningMenu.TurnOffWarningMenu();
        }

        private void OnResumeButtonClick()
        {
            OnResumeButtonPressed?.Invoke(this, EventArgs.Empty);
        }

        private void OnSettingsButtonClick()
        {
            HideButtons();
            m_settingsMenu.gameObject.SetActive(true);
        }

        private void OnMainMenuButtonClick()
        {
            m_warningMenu.TurnOnWarningMenu();
            HideButtons();
        }

        public void TurnOnPauseMenu()
        {
            ShowButtons();
            m_pauseMenuBackground.SetActive(true);
        }

        public void TurnOffPauseMenu()
        {
            HideButtons();
            m_pauseMenuBackground.SetActive(false);
        }
        
        private void SettingsMenuOnBackToggle(object sender, EventArgs e)
        {
            m_settingsMenu.gameObject.SetActive(false);
            ShowButtons();
        }
        
        private void ShowButtons()
        {
            m_resumeButton.gameObject.SetActive(true);
            m_settingsButton.gameObject.SetActive(true);
            m_mainMenuButton.gameObject.SetActive(true);
        }

        private void HideButtons()
        {
            m_resumeButton.gameObject.SetActive(false);
            m_settingsButton.gameObject.SetActive(false);
            m_mainMenuButton.gameObject.SetActive(false);
        }

        public void HideOnPauseEnd()
        {
            if (m_settingsMenu.gameObject.activeSelf)
            {
                m_settingsMenu.gameObject.SetActive(false);
            }

            if (m_warningMenu.gameObject.activeSelf)
            {
                m_warningMenu.TurnOffWarningMenu();
            }
        }
    }
}
