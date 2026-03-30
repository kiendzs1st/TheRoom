using System;
using UnityEngine;

namespace PlayerFolder
{
    // ReSharper disable once InconsistentNaming
    public class Player_PlayerMovementController : PlayerComponent
    {
        private const float BASE_SPEED = 5f;
        
        [Header("Player Speed")]
        [Range(1f, 20f)]
        [SerializeField] private float m_speed;
        
        private CharacterController m_characterController;

        private void Awake()
        {
            m_characterController = GetComponent<CharacterController>();
        }

        private void Start()
        {
            m_player.PlayerCameraHandler.OnCameraTurnOn += PlayerCameraHandlerOnCameraTurnOn;
            m_player.PlayerCameraHandler.OnCameraTurnOff += PlayerCameraHandlerOnCameraTurnOff;
        }

        private void PlayerCameraHandlerOnCameraTurnOff(object sender, EventArgs e)
        {
            ResetSpeed();
        }

        private void PlayerCameraHandlerOnCameraTurnOn(object sender, EventArgs e)
        {
            m_speed /= 2;
        }

        public void ProcessMove(Vector2 input)
        {
            var moveDirection = Vector3.zero;
            moveDirection.x = input.x;
            moveDirection.z = input.y;
            m_characterController.Move(transform.TransformDirection(moveDirection.normalized) 
                                       * (m_speed * Time.deltaTime));

            m_player.PlayerLookingController.IsMoving = input switch
            {
                _ when input.Equals(Vector3.zero) => false,
                _ => true
            };
        }

        public void ResetSpeed()
        {
            m_speed = BASE_SPEED;
        }
    }
}