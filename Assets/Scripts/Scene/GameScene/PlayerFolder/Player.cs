using PlayerFolder;
using Scene.GameScene.PlayerFolder;
using UnityEngine;

namespace GameScene.PlayerFolder
    {
        public class Player : MonoBehaviour
        {
            public Player_PlayerInputHandler PlayerInputHandler {get; private set;}
            public Player_PlayerInteractionHandler PlayerInteractionHandler {get; private set;}
            public Player_PlayerLookingController PlayerLookingController {get; private set;}
            public Player_PlayerMovementController PlayerMovementController {get; private set;}
            public Player_PlayerInteractionUIHandler PlayerInteractionUIHandler {get; private set;}
            public Player_PlayerCameraHandler  PlayerCameraHandler {get; private set;}
            public Player_PlayerJumpScareHandler PlayerJumpScareHandler {get; private set;}
            public Player_PlayerFlashLightHandler PlayerFlashLightHandler {get; private set;}
            public Player_PlayerSoundEffectHandler PlayerSoundEffectHandler {get; private set;}

            private Vector3 m_spawnPosition;
            private Quaternion m_spawnRotation;

            private void Awake()
            {
                PlayerInputHandler = GetComponent<Player_PlayerInputHandler>();
                PlayerMovementController = GetComponent<Player_PlayerMovementController>();
                PlayerInteractionHandler = GetComponent<Player_PlayerInteractionHandler>();
                PlayerLookingController = GetComponent<Player_PlayerLookingController>();
                PlayerInteractionUIHandler = GetComponent<Player_PlayerInteractionUIHandler>();
                PlayerCameraHandler = GetComponent<Player_PlayerCameraHandler>();
                PlayerJumpScareHandler = GetComponent<Player_PlayerJumpScareHandler>();
                PlayerFlashLightHandler = GetComponent<Player_PlayerFlashLightHandler>();
                PlayerSoundEffectHandler = GetComponent<Player_PlayerSoundEffectHandler>();

                m_spawnPosition = transform.position;
                m_spawnRotation = transform.rotation;
            }

         
            private void Update()
            {
                PlayerMovementController.ProcessMove(PlayerInputHandler.MoveInputDirection);
                PlayerLookingController.ProcessLook(PlayerInputHandler.LookInputDirection);
                
                PlayerInteractionHandler.ProcessCasting();
            }
            
            public void ResetPlayerState()
            {
                var controller = GetComponent<CharacterController>();
                controller.enabled = false;
                transform.SetPositionAndRotation(m_spawnPosition, m_spawnRotation);
                controller.enabled = true;
            }
        }
    }
