using System;
using UnityEngine;
using UnityEngine.UI;

namespace Menu
{
    public class WarningMenu : MonoBehaviour
    {
        [Header("Warning Utilities")]
        [SerializeField] private GameObject m_warningSign;
        [SerializeField] private Button m_yesButton;
        [SerializeField] private Button m_noButton;

        public event EventHandler OnYesButtonPressed;
        public event EventHandler OnNoButtonPressed;
        
        private void Awake()
        {
            m_warningSign.SetActive(false);
            m_yesButton.gameObject.SetActive(false);
            m_noButton.gameObject.SetActive(false);
        }
        
        private void Start()
        {
            m_yesButton.onClick.AddListener(() => OnYesButtonPressed?.Invoke(this, EventArgs.Empty));
            m_noButton.onClick.AddListener(() => OnNoButtonPressed?.Invoke(this, EventArgs.Empty));
        }

        public void TurnOnWarningMenu()
        {
            m_warningSign.SetActive(true);
            m_yesButton.gameObject.SetActive(true);
            m_noButton.gameObject.SetActive(true);
        }

        public void TurnOffWarningMenu()
        {
            m_warningSign.SetActive(false);
            m_yesButton.gameObject.SetActive(false);
            m_noButton.gameObject.SetActive(false);
        }
    }
}
