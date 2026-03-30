using Enum;
using Interaction;
using PlayerFolder;
using UnityEngine;

namespace Scene.GameScene.PlayerFolder
{
    // ReSharper disable once InconsistentNaming
    public class Player_PlayerInteractionHandler : PlayerComponent
    {
        [Header("Interaction distance")]
        [Range(1f, 10f)]
        [SerializeField] private float m_interactionDistance = 5f;
        [Header("Interaction layer")]
        [SerializeField] private LayerMask m_interactionLayer;

        private ICanInteract m_currentInteractObject;
        private CameraState m_currentCameraState = CameraState.TurnOff;
        private bool m_canInteractWithObject;
        
        private void Start()
        {
            m_player.PlayerCameraHandler.OnCameraTurnOn += (_, e) =>
            {
                m_currentCameraState = e.CameraState;
            };
            m_player.PlayerCameraHandler.OnCameraTurnOff += (_, e) =>
            {
                m_currentCameraState = e.CameraState;
            };
        }
        
        public void InteractWithObject()
        {
            if (!m_canInteractWithObject || m_currentInteractObject is null)
            {
                return;
            }

            if (m_currentInteractObject is global::InteractableObject.InteractableObject)
            {
                if (!m_player.PlayerCameraHandler.IsCameraPickedUp)
                {
                    return;
                }
            }
            m_currentInteractObject.OnInteraction(m_player);
        }
        
        // ReSharper disable Unity.PerformanceAnalysis
        public void ProcessCasting()
        {
            var headForward = m_player.PlayerLookingController.GetPlayerVisionTransform().forward;
            var headPosition = m_player.PlayerLookingController.GetPlayerVisionTransform().position;
            var ray = new Ray(headPosition, headForward);
            var castStatus 
                = Physics.Raycast(ray, out var hit, m_interactionDistance, m_interactionLayer);

            if (!castStatus
                || !hit.collider.TryGetComponent(out ICanInteract interactObject)
                || m_currentCameraState is CameraState.TurnOn
                || (interactObject is global::InteractableObject.InteractableObject
                    && (!m_player.PlayerCameraHandler.IsCameraPickedUp
                    || !m_player.PlayerFlashLightHandler.IsHavingFlashLight)))
            {
                ClearCurrentInteractable();
                return;
            }

            if (m_currentInteractObject != interactObject)
            {
                ClearCurrentInteractable();
                m_canInteractWithObject = true;
                m_currentInteractObject = interactObject;
                m_currentInteractObject.OnInteractionEnter(m_player);
            }
        }
        
        private void ClearCurrentInteractable()
        {
            if (m_currentInteractObject != null)
            {
                m_canInteractWithObject = false;
                m_currentInteractObject.OnInteractionExit(m_player);
                m_currentInteractObject = null;
            }
        }
        
        public void SetCameraState(CameraState cameraState)
        {
            m_currentCameraState = cameraState;
        }
    }
}