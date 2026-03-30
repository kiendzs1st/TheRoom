using System;
using Menu;
using Menu.Menu;
using PlayerFolder;
using TMPro;
using UnityEngine;

namespace Scene.GameScene.PlayerFolder
{
    // ReSharper disable once InconsistentNaming
    public class Player_PlayerInteractionUIHandler : PlayerComponent
    {
        [Header("Button UI GameObject")]
        [SerializeField] private GameObject m_buttonUI;
        [SerializeField] private TextMeshProUGUI m_buttonText;
        [Header("Control setting menu")]
        [SerializeField] private ControlSettingMenu m_controlSettingMenu;

        private void Awake()
        {
            m_buttonUI.SetActive(false);
            m_buttonText.text = ControlSettingTools.GetKeyBinding(ControlType.Interact);
        }

        private void Start()
        {
            m_controlSettingMenu.OnKeyBindChanged += ControlSettingMenuOnKeyBindChanged;
        }

        private void ControlSettingMenuOnKeyBindChanged(object sender, EventArgs e)
        {
            m_buttonText.text = ControlSettingTools.GetKeyBinding(ControlType.Interact);
        }

        public void ShowButtonUI()
        {
            m_buttonUI.SetActive(true);
        }

        public void HideButtonUI()
        {
                m_buttonUI.SetActive(false);
        }
    }
}