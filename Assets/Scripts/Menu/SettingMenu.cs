using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using AudioType = Scene.GameScene.Audio.AudioType;

namespace Menu
{
    public class SettingMenu : MonoBehaviour
    {
        [Header("Utilities button")]
        [SerializeField] private Button m_applyButton;
        [SerializeField] private Button m_backButton;

        [Header("Sub menu buttons")]
        [SerializeField] private Button m_audioMenuButton;
        [SerializeField] private Button m_displayMenuButton;
        [SerializeField] private Button m_controlMenuButton;

        [Header("Sub menu")]
        [SerializeField] private GameObject m_audioMenu;
        [SerializeField] private GameObject m_displayMenu;
        [SerializeField] private GameObject m_controlMenu;
        
        public event EventHandler OnBackToggle;

        private readonly Dictionary<MenuType, GameObject> m_subMenus = new();

        private void Awake()
        {
            InitSubMenuList();

            m_audioMenuButton.onClick.AddListener(() => ToggleMenu(MenuType.Audio));
            m_displayMenuButton.onClick.AddListener(() => ToggleMenu(MenuType.Display));
            m_controlMenuButton.onClick.AddListener(() => ToggleMenu(MenuType.Control));
            m_applyButton.onClick.AddListener((() =>
            {
                OnBackToggle?.Invoke(this, EventArgs.Empty);
                SaveSettings();
            }));
            m_backButton.onClick.AddListener(() => OnBackToggle?.Invoke(this, EventArgs.Empty));

            ToggleMenu(MenuType.Audio);
        }

        private void InitSubMenuList()
        {
            m_subMenus.Add(MenuType.Audio, m_audioMenu);
            m_subMenus.Add(MenuType.Display, m_displayMenu);
            m_subMenus.Add(MenuType.Control, m_controlMenu);
        }

        private void ToggleMenu(MenuType menuType)
        {
            foreach (var key in m_subMenus.Keys)
            {
                m_subMenus[key].SetActive(key == menuType);
            }
        }

        private void SaveSettings()
        {
            PlayerPrefs.Save();
        }
    }

    public enum MenuType
    {
        Audio,
        Display,
        Control
    }
}