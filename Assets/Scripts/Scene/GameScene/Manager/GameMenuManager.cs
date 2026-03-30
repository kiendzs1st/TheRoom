using System;
using GameScene.Manager;
using Menu;
using UnityEngine;

namespace Scene.GameScene.Manager
{
    public class GameMenuManager : MonoBehaviour
    {
        [Header("Pause Menu")]
        [SerializeField] private PauseMenu m_pauseMenu;
        
        private bool m_isGamePaused;

        private void Awake()
        {
            m_pauseMenu.gameObject.SetActive(false);
            DisableCursor();
        }

        private void Start()
        {
            GameInputManager.Instance.OnPauseToggled += GameInputManagerOnPauseToggled;
            m_pauseMenu.OnResumeButtonPressed += PauseMenuOnResumeButtonPressed;
        }

        private void PauseMenuOnResumeButtonPressed(object sender, EventArgs e)
        {
            m_pauseMenu.gameObject.SetActive(false);
            Time.timeScale = 1;
            DisableCursor();
        }

        private void GameInputManagerOnPauseToggled(object sender, EventArgs e)
        {
            m_isGamePaused = !m_isGamePaused;
            m_pauseMenu.HideOnPauseEnd();
            PauseGame();
            ToggleSettingsMenu();
        }
        
        private void ToggleSettingsMenu()
        {
            if (m_isGamePaused)
            {
                m_pauseMenu.gameObject.SetActive(true);
                m_pauseMenu.TurnOnPauseMenu();
            }
            else
            {
                m_pauseMenu.TurnOffPauseMenu();
                m_pauseMenu.gameObject.SetActive(false);
            }
        }

        private void PauseGame()
        {
            if (m_isGamePaused)
            {
                Time.timeScale = 0;
                EnableCursor();
            }
            else
            {
                Time.timeScale = 1;
                DisableCursor();
            }
        }
        
        private void EnableCursor()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void DisableCursor()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            StartCoroutine(ForceCursorLock());
        }

        private System.Collections.IEnumerator ForceCursorLock()
        {
            yield return null;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}