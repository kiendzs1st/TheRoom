using Audio;
using Furniture;
using PlayerFolder;
using Scene.GameScene.Audio;
using UnityEngine;
using AudioType = Scene.GameScene.Audio.AudioType;

namespace GameScene.PlayerFolder
{
    // ReSharper disable once InconsistentNaming
    public class Player_PlayerFlashLightHandler : PlayerComponent
    {
        [Header("FlashLight position")]
        [SerializeField] private Transform m_flashLightPosition;

        private FlashLight m_flashLight;
        public bool IsHavingFlashLight => m_flashLight != null;

        public Transform GetFlashLightPosition()
        {
            return m_flashLightPosition;
        }

        public void SetFlashLight(FlashLight flashLight)
        {
            m_flashLight = flashLight;
        }

        public void ToggleFlashLight()
        {
            if (m_flashLight == null)
            {
                Debug.Log("FlashLight is null");
                return;
            }
            
            AudioManager.Instance.PlaySoundEffect(AudioType.Click);

            switch (m_flashLight.FlashLightStatus)
            {
                case FlashLightStatus.Off:
                    m_flashLight.gameObject.SetActive(true);
                    m_flashLight.TurnOn();
                    m_flashLight.FlashLightStatus = FlashLightStatus.On;
                    break;
                case FlashLightStatus.On:
                    m_flashLight.TurnOff();
                    m_flashLight.FlashLightStatus = FlashLightStatus.Off;
                    m_flashLight.gameObject.SetActive(false);
                    break;
            }
        }

        public void TurnOffFlashLight()
        {
            m_flashLight.TurnOff();
            m_flashLight.FlashLightStatus = FlashLightStatus.Off;
            m_flashLight.gameObject.SetActive(false);
        }
    }
}