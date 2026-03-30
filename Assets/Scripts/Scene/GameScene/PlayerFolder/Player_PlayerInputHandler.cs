using System;
using Enum;
using GameScene.Manager;
using PlayerFolder;
using UnityEngine;
using AudioType = Scene.GameScene.Audio.AudioType;

namespace GameScene.PlayerFolder
{
    // ReSharper disable once InconsistentNaming
    public class Player_PlayerInputHandler : PlayerComponent
    {
        public Vector2 MoveInputDirection { get; private set; }
        public Vector2 LookInputDirection { get; private set; }

        private bool m_isWalking;

        private void Start()
        {
            BindEventsWithActions();
        }

        private void BindEventsWithActions()
        {
            var gameInput = GameInputManager.Instance;

            gameInput.OnMovingPerformed += OnMovePerformed;
            gameInput.OnMovingCanceled += OnMoveCanceled;
            gameInput.OnLookingPerformed += OnLookPerformed;
            gameInput.OnLookingCanceled += OnLookCanceled;
            gameInput.OnInteractPerformed += OnInteract;
            gameInput.OnCameraTogglePerformed += OnToggleCamera;
            gameInput.OnCameraTakePicturePerformed += OnTakePhoto;
            gameInput.OnFlashLightTogglePerformed += OnToggleFlashlight;
            
            m_player.PlayerCameraHandler.OnCameraTurnOn += (_, _) =>
            {
                gameInput.TurnOffPlayerInteraction();
            };
            m_player.PlayerCameraHandler.OnCameraTurnOff += (_, _) =>
            {
                gameInput.TurnOnPlayerInteraction();
            };
        }

        private void OnDestroy()
        {
            var gameInput = GameInputManager.Instance;

            gameInput.OnMovingPerformed -= OnMovePerformed;
            gameInput.OnMovingCanceled -= OnMoveCanceled;
            gameInput.OnLookingPerformed -= OnLookPerformed;
            gameInput.OnLookingCanceled -= OnLookCanceled;
            gameInput.OnInteractPerformed -= OnInteract;
            gameInput.OnCameraTogglePerformed -= OnToggleCamera;
            gameInput.OnCameraTakePicturePerformed -= OnTakePhoto;
            gameInput.OnFlashLightTogglePerformed -= OnToggleFlashlight;
        }

        private void OnMovePerformed(object sender, GameInputManager.OnMovingPerformedEventArgs e)
        {
            MoveInputDirection = e.MoveDirection;

            if (!m_isWalking)
            {
                m_isWalking = true;
                m_player.PlayerSoundEffectHandler.PlaySoundEffect(AudioType.Walking);
            }
        }

        private void OnMoveCanceled(object sender, EventArgs e)
        {
            MoveInputDirection = Vector2.zero;

            if (m_isWalking)
            {
                m_isWalking = false;
                m_player.PlayerSoundEffectHandler.StopSoundEffect(AudioType.Walking);
            }
        }

        private void OnLookPerformed(object sender, GameInputManager.OnLookingPerformedEventArgs e)
        {
            LookInputDirection = e.LookDirection;
        }

        private void OnLookCanceled(object sender, EventArgs e)
        {
            LookInputDirection = Vector2.zero;
        }

        private void OnInteract(object sender, EventArgs e)
        {
            m_player.PlayerInteractionHandler.InteractWithObject();
        }

        private void OnToggleCamera(object sender, EventArgs e)
        {
            m_player.PlayerCameraHandler.ToggleCamera();
        }

        private void OnTakePhoto(object sender, EventArgs e)
        {
            if (m_player.PlayerCameraHandler.CameraState.Equals(CameraState.TurnOn))
            {
                StartCoroutine(m_player.PlayerCameraHandler.TakingPictureProcess());
            }
        }

        private void OnToggleFlashlight(object sender, EventArgs e)
        {
            m_player.PlayerFlashLightHandler.ToggleFlashLight();
        }
    }
}