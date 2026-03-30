using Menu;
using Menu.Menu;
using TMPro;
using UnityEngine;

namespace GameScene.UI
{
    public class InteractionGuidelineUI : MonoBehaviour
    {
        private const float DURATION = 3f;
        
        [Header("UI Text")]
        [SerializeField] private TextMeshProUGUI m_interactUI;
        [Header("Control Settings")]
        [SerializeField] private ControlSettingMenu m_controlSettingMenu; 

        private float m_timer;

        private void Start()
        {
            ChangeText();

            m_controlSettingMenu.OnKeyBindChanged += (_, _) => ChangeText();
        }

        private void ChangeText()
        {
            var text = ControlSettingTools.GetKeyBinding(ControlType.Interact);
            m_interactUI.text = "Press [" + text + "] to interact with objects";
            
        }

        private void Update()
        {
            HandleUI();
        }

        private void HandleUI()
        {
            m_timer += Time.deltaTime;
            if (m_timer > DURATION)
            {
                m_interactUI.gameObject.SetActive(false);
            }
        }
    }
}
