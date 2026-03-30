using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GameScene.Manager
{
    public class GameInputManager : MonoBehaviour
    {
        
        public static GameInputManager Instance { get; private set; }
        
        private GameInput m_gameInput;
        private Player_InputAction m_playerInputAction;
        private bool m_isGamePaused;

        public float MouseSensitivity { get; set; } = 20f;

        public class OnMovingPerformedEventArgs : EventArgs
        {
            public Vector2 MoveDirection;
            public OnMovingPerformedEventArgs(Vector3 moveDirection)
            {
                MoveDirection = moveDirection;
            }
        }

        public class OnLookingPerformedEventArgs : EventArgs
        {
            public Vector2 LookDirection;
            public OnLookingPerformedEventArgs(Vector3 lookDirection)
            {
                LookDirection = lookDirection;
            }
        }

        public event EventHandler OnPauseToggled;
        public event EventHandler<OnMovingPerformedEventArgs> OnMovingPerformed;
        public event EventHandler OnMovingCanceled;
        public event EventHandler<OnLookingPerformedEventArgs> OnLookingPerformed;
        public event EventHandler OnLookingCanceled;
        public event EventHandler OnInteractPerformed;
        public event EventHandler OnCameraTogglePerformed;
        public event EventHandler OnCameraTakePicturePerformed;
        public event EventHandler OnFlashLightTogglePerformed;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            
            m_gameInput = new GameInput();
            m_playerInputAction = new Player_InputAction();
            
            m_gameInput.Setting.Pause.performed += OnPausePressed;
            BindPlayerActionsWithEvents();
        }

        private void Start()
        {
            if (PlayerPrefs.HasKey("rebinds"))
            {
                m_playerInputAction.asset.LoadBindingOverridesFromJson(
                    PlayerPrefs.GetString("rebinds"));
            }
        }

        private void BindPlayerActionsWithEvents()
        {
            m_playerInputAction.Movement.Moving.performed
                += ctx => OnMovingPerformed?.Invoke(this,
                    new OnMovingPerformedEventArgs(ctx.ReadValue<Vector2>()));
            m_playerInputAction.Movement.Moving.canceled
                += _ => OnMovingCanceled?.Invoke(this, EventArgs.Empty);
            m_playerInputAction.Look.Looking.performed
                += ctx => OnLookingPerformed?.Invoke(this,
                    new OnLookingPerformedEventArgs(ctx.ReadValue<Vector2>()));
            m_playerInputAction.Look.Looking.canceled
                += _ => OnLookingCanceled?.Invoke(this, EventArgs.Empty);
            m_playerInputAction.Interaction.Interact.performed
                += _ => OnInteractPerformed?.Invoke(this, EventArgs.Empty);
            m_playerInputAction.Camera.Toggle.performed
                += _ => OnCameraTogglePerformed?.Invoke(this, EventArgs.Empty);
            m_playerInputAction.Camera.TakePhoto.performed
                += _ => OnCameraTakePicturePerformed?.Invoke(this, EventArgs.Empty);
            m_playerInputAction.FlashLight.Toggle.performed
                += _ => OnFlashLightTogglePerformed?.Invoke(this, EventArgs.Empty);
        }

        private void OnEnable()
        {
            m_gameInput.Enable();
            m_gameInput.Setting.Enable();
            m_playerInputAction.Enable();
        }

        private void OnDisable()
        {
            m_gameInput.Setting.Disable();
            m_gameInput.Disable();
            m_playerInputAction.Disable();
        }

        private void OnDestroy()
        {
            m_gameInput.Setting.Pause.performed -= OnPausePressed;

            m_gameInput.Dispose();
        }

        private void OnPausePressed(InputAction.CallbackContext ctx)
        {
            OnPauseToggled?.Invoke(this, EventArgs.Empty);
        }

        public void TurnOnPlayerInteraction()
        {
            m_playerInputAction.Interaction.Interact.Enable();   
        }

        public void TurnOffPlayerInteraction()
        {
            m_playerInputAction.Interaction.Interact.Disable();
        }

        public void LockPlayerInput()
        {
            m_playerInputAction.Disable();
        }
        
        public void UnlockPlayerInput()
        {
            m_playerInputAction.Enable();
        }

        public void LockPlayerMovementAndLooking()
        {
            m_playerInputAction.Movement.Disable();
            m_playerInputAction.Look.Disable();
        }

        public void UnlockPlayerMovementAndLooking()
        {
            m_playerInputAction.Movement.Enable();
            m_playerInputAction.Look.Enable();
        }
        
        public Player_InputAction GetPlayerInput()
        {
            return m_playerInputAction;
        }
    }
}