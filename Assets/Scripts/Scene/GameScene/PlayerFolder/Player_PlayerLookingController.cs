using System.Collections;
using GameScene.Manager;
using PlayerFolder;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GameScene.PlayerFolder
{
    // ReSharper disable once InconsistentNaming
    public class Player_PlayerLookingController : PlayerComponent
    {
        private const float BASE_NORMAL_FOV = 60f;
        private const float BASE_CAMERA_FOV = 20f;
        private const float CAMERA_MOUSE_SENSITIVITY = 2f;
        private const float BASE_VIGNETTE_INTENSITY = 0f;
        private const float CAMERA_VIGNETTE_INTENSITY = 0.2f;
        private const float TRANSITION_DURATION = 0.2f;
        private const float SHAKING_AMPLITUDE = 0.3f;
        private const float SHAKING_SPEED = 10f;
        
        [Header("Crosshair")]
        [SerializeField] private GameObject m_crosshair;
        [Header("Player vision")]
        [SerializeField] private Camera m_playerVision;
        [Header("Volume")]
        [SerializeField] private Volume m_volume;
        [Header("Mouse sensitivity")]
        [Header("X Rotation limit")]
        [Range(80f, 90f)]
        [SerializeField] private float m_xRotationLimit = 80f;

        public bool IsMoving { get; set; }
        public Camera PlayerVision
        {
            get => m_playerVision;
            set => m_playerVision = value;
        }

        private Vignette m_vignette;
        private Vector3 m_playerVisionBaseLocalPosition;
        
        private float m_xRotation;
        private float m_baseMouseSensitivity;
        private bool m_canShakeCamera;

        private void Start()
        {
            m_player.PlayerCameraHandler.OnCameraTurnOn += PlayerCameraHandlerOnCameraTurnOn;
            m_player.PlayerCameraHandler.OnCameraTurnOff += PlayerCameraHandlerOnCameraTurnOff;

            m_baseMouseSensitivity = GameInputManager.Instance.MouseSensitivity;
            m_playerVisionBaseLocalPosition =  m_playerVision.transform.localPosition;

            if (!m_volume.profile.TryGet(out m_vignette))
            {
                var error = "The volume profile doesn't have vignette";
                throw new InvalidImportException(error);
            }
        }

        private void Update()
        {
            ShakingCamera();
        }

        private void PlayerCameraHandlerOnCameraTurnOff(
            object sender, 
            Player_PlayerCameraHandler.OnCameraToggleEvetArgs e)
        {
            StartCoroutine(TurnOffCamera());
            m_canShakeCamera = false;
            m_playerVision.transform.localPosition = m_playerVisionBaseLocalPosition;
            m_crosshair.SetActive(true);
        }

        private void PlayerCameraHandlerOnCameraTurnOn(
            object sender, 
            Player_PlayerCameraHandler.OnCameraToggleEvetArgs e)
        {
            StartCoroutine(TurnOnCamera());
            m_canShakeCamera = true;
            m_crosshair.SetActive(false);
        }


        public void ProcessLook(Vector2 input)
        {
            var mouseX = input.x;
            var mouseY = input.y;
            
            m_xRotation -= (mouseY * Time.deltaTime * GameInputManager.Instance.MouseSensitivity);
            m_xRotation = Mathf.Clamp(m_xRotation, -m_xRotationLimit, m_xRotationLimit);
            m_playerVision.transform.localRotation = Quaternion.Euler(m_xRotation, 0, 0);
            transform.Rotate(Vector3.up * (mouseX * Time.deltaTime * GameInputManager.Instance.MouseSensitivity));
        }

        private IEnumerator TurnOnCamera()
        {
            yield return TurnOnCameraEffect();
            GameInputManager.Instance.MouseSensitivity = CAMERA_MOUSE_SENSITIVITY;
        }

        private IEnumerator TurnOffCamera()
        {
            yield return TurnOffCameraEffect();
            GameInputManager.Instance.MouseSensitivity = m_baseMouseSensitivity;
        }

        public void ForceTurnOffCamera()
        {
            GameInputManager.Instance.MouseSensitivity = m_baseMouseSensitivity;
            m_vignette.intensity.value = BASE_VIGNETTE_INTENSITY;
            m_playerVision.fieldOfView = BASE_NORMAL_FOV;
            m_player.PlayerMovementController.ResetSpeed();
            m_canShakeCamera = false;
        }

        private IEnumerator TurnOnCameraEffect()
        {
            var time = 0f;
            while (time < TRANSITION_DURATION)
            {
                time += Time.deltaTime;
                var vignetteIntensity 
                    = Mathf.Lerp(BASE_VIGNETTE_INTENSITY,
                        CAMERA_VIGNETTE_INTENSITY,
                        time / TRANSITION_DURATION);
                m_vignette.intensity.value = vignetteIntensity;
                
                var fieldOfView = Mathf.Lerp(BASE_NORMAL_FOV,
                    BASE_CAMERA_FOV,
                    time / TRANSITION_DURATION);
                m_playerVision.fieldOfView = fieldOfView;
                yield return null;
            }
        }

        private IEnumerator TurnOffCameraEffect()
        {
            var time = 0f;
            while (time < TRANSITION_DURATION)
            {
                time += Time.deltaTime;
                var vignetteIntensity = Mathf.Lerp(
                    CAMERA_VIGNETTE_INTENSITY,
                    BASE_VIGNETTE_INTENSITY,
                    time / TRANSITION_DURATION);
                m_vignette.intensity.value = vignetteIntensity;
                
                var fieldOfView = Mathf.Lerp(BASE_CAMERA_FOV,
                    BASE_NORMAL_FOV,
                    time / TRANSITION_DURATION);
                m_playerVision.fieldOfView = fieldOfView;
                yield return null;
            }
        }

        private void ShakingCamera()
        {
            if (!m_canShakeCamera || !IsMoving)
            {
                return;
            }

            var perlinX =
                (Mathf.PerlinNoise(Time.time * SHAKING_SPEED, 0f) - 0.5f)
                * SHAKING_AMPLITUDE;

            var perlinY =
                (Mathf.PerlinNoise(0f, Time.time * SHAKING_SPEED) - 0.5f)
                * SHAKING_AMPLITUDE;

            var perlinZ =
                (Mathf.PerlinNoise(Time.time * SHAKING_SPEED, Time.time * SHAKING_SPEED) - 0.5f)
                * SHAKING_AMPLITUDE;

            m_playerVision.transform.localPosition =
                m_playerVisionBaseLocalPosition +
                new Vector3(perlinX, perlinY, perlinZ);
        }

        public void TurnOff()
        {
            
        }

        public void TurnOnCursor()
        {
            m_crosshair.SetActive(true);
        }

        public Transform GetPlayerVisionTransform()
        {
            return m_playerVision.transform;
        }
    }
}