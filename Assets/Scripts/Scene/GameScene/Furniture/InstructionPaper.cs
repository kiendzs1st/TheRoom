using GameScene.Manager;
using GameScene.PlayerFolder;
using Interaction;
using Menu;
using Menu.Menu;
using TMPro;
using UnityEngine;

namespace GameScene.Furniture
{
    public class InstructionPaper : MonoBehaviour, ICanInteract
    {
        [Header("Instruction UI")]
        [SerializeField] private GameObject m_instructionUI;
        [SerializeField] private TextMeshProUGUI m_instructionText1;
        [SerializeField] private TextMeshProUGUI m_instructionText2;
        [Header("Interaction UI")]
        [SerializeField] private GameObject m_interactUI;
        [Header("Control setting menu")]
        [SerializeField] private ControlSettingMenu m_controlSettingMenu;

        private bool m_isInteracting;

        private string m_interactText;
        private string m_toggleCameraText;
        private string m_takePhotoText;
        private string m_toggleFlashLightText;
        
        private void Awake()
        {
            m_instructionUI.SetActive(false);
            m_interactUI.SetActive(false);
        }

        private void Start()
        {
            InitStringText();
            SetInstructionText1();
            SetInstructionText2();

            m_controlSettingMenu.OnKeyBindChanged += (_, _) =>
            {
                InitStringText();
                SetInstructionText1();
                SetInstructionText2();
            };
        }

        private void InitStringText()
        {
            m_interactText = ControlSettingTools.GetKeyBinding(ControlType.Interact);
            m_toggleCameraText = ControlSettingTools.GetKeyBinding(ControlType.ToggleCamera);
            m_takePhotoText = ControlSettingTools.GetKeyBinding(ControlType.TakePhoto);
            m_toggleFlashLightText = ControlSettingTools.GetKeyBinding(ControlType.ToggleFlash);
        }
        

        private void SetInstructionText1()
        {
            string text1 =
                $"Welcome…" +
                "\nWelcome to *my* dream…" +
                "\nDo you think you’re awake?" +
                "\nHow pitiful. In here… everything is wrong. " +
                "But you won’t notice — not unless you look very, very closely…" +
                "\n---" +
                "\n**The rules are simple…**" +
                "\n• Wander around the room… and search." +
                "\n• Pick up useful items:" +
                "\n  o Press [" + m_interactText + "] to pick up and interact." +
                "\n---" +
                "\n**First… you will need light.**" +
                "\n• Pick up the **flashlight**." +
                "\n• Press [" + m_toggleFlashLightText + "] to turn it on/off." +
                "\nDon’t let the darkness consume you…" +
                "\nOr go ahead and try… I don’t mind." +
                "\n---" +
                "\n**But light alone is not enough…**" +
                "\n• Pick up the **Camera**." +
                "\n• Press ["+ m_toggleCameraText +"] to open the camera." +
                "\n• Press [" + m_takePhotoText + "] to take a photo." +
                "\nSome changes… need to be observed.\n";
            
            m_instructionText1.text = text1;
        }

        private void SetInstructionText2()
        {
            string text2 =
                "**And this is how you survive…**" +
                "\n• If something feels… *wrong*…" +
                "\n→ Take a photo of it." +
                "\n• If you believe there is an **anomaly**…" +
                "\n→ Go to the **Door** and interact ["+ m_interactText +"]." +
                "\n• If everything seems… “normal” (heh…)" +
                "\n→ Go to the **Bed** and interact ["+ m_interactText +"]." +
                "\n---" +
                "\nOne mistake…" +
                "\nis all it takes for you to pay the price." +
                "\n---" +
                "\nI will always be here…" +
                "\nWatching you…" +
                "\nPlaying with you…" +
                "\nUntil you can no longer tell what is real… and what is not…" +
                "\nHeh… begin." +
                "\nHope you can survive until 8 a.m\n";
            m_instructionText2.text = text2;
        }

        public void OnInteraction(Player player)
        {
            if (!m_isInteracting)
            {
                GameInputManager.Instance.LockPlayerMovementAndLooking();
                m_instructionUI.SetActive(true);
                m_isInteracting = true;
            }
            else
            {
                GameInputManager.Instance.UnlockPlayerMovementAndLooking();
                m_instructionUI.SetActive(false);
                m_isInteracting = false;
            }
        }

        public void OnInteractionEnter(Player player)
        {
            m_interactUI.SetActive(true);
        }

        public void OnInteractionExit(Player player)
        {
            m_interactUI.SetActive(false);
        }
    }
}
