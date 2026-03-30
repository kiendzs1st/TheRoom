using GameScene.InteractableObject;
using GameScene.PlayerFolder;
using InteractableObject;
using PlayerFolder;
using UnityEngine;

namespace Furniture
{
    public class FlashLight : PickableObject
    {
        [Header("Spot light")]
        [SerializeField] private GameObject m_spotLight;

        public FlashLightStatus FlashLightStatus { get; set; } = FlashLightStatus.Off;

        private void Awake()
        {
            m_spotLight.SetActive(false);
        }

        public void TurnOn()
        {
            m_spotLight.SetActive(true);
        }

        public void TurnOff()
        {
            m_spotLight.SetActive(false);
        }

        public override void OnInteraction(Player player)
        {
            base.OnInteraction(player);
            
            transform.SetParent(player.PlayerLookingController.GetPlayerVisionTransform());
            transform.position = player.PlayerFlashLightHandler.GetFlashLightPosition().position;
            transform.forward = player.transform.forward;
            
            player.PlayerFlashLightHandler.SetFlashLight(this);
            transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
            gameObject.SetActive(false);
        }
    }
    
    public enum FlashLightStatus
    {
        On,
        Off
    }
}
