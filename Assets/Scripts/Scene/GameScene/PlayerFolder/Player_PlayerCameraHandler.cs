using System;
using System.Collections;
using Entity;
using Enum;
using GameScene.Manager;
using PlayerFolder;
using Scene.GameScene.Manager;
using UI;
using UnityEngine;
using AudioType = Scene.GameScene.Audio.AudioType;

namespace GameScene.PlayerFolder
{
    // ReSharper disable once InconsistentNaming
    public class Player_PlayerCameraHandler : PlayerComponent
    {
        private const int BASE_TAKE_COUNTER = 3;

        [Header("Camera UI")]
        [SerializeField] private GameObject m_cameraUI;
        [Header("Flash light")]
        [SerializeField] private CameraFlashLight m_cameraFlashLight;

        public class OnCameraToggleEvetArgs : EventArgs
        {
            public readonly CameraState CameraState;

            public OnCameraToggleEvetArgs(CameraState cameraState)
            {
                CameraState = cameraState;
            }
        }

        public event EventHandler<OnCameraToggleEvetArgs> OnCameraTurnOn;
        public event EventHandler<OnCameraToggleEvetArgs> OnCameraTurnOff;

        private int m_takeCounter = 3;
        private bool m_canTakePicture = true;
        private GameObject m_currentAnomalyGameObject;
        
        public bool IsCameraPickedUp { get; set; }
        
        private CameraState m_cameraState = CameraState.TurnOff;
        public CameraState CameraState
        {
            get => m_cameraState;
            set => m_cameraState = value;
        }

        private void Awake()
        {
            TurnOffCamera();
        }


        private void Start()
        {
            LoopManager.Instance.OnLoopToggle += (_, _) =>
            {
                m_takeCounter = BASE_TAKE_COUNTER;
                m_canTakePicture = true;
            };
        }

        public void ToggleCamera()
        {
            if (!IsCameraPickedUp)
            {
                return;
            }
            switch (m_cameraState)
            {
                case CameraState.TurnOff:
                    TurnOnCamera();
                    m_cameraState = CameraState.TurnOn;
                    OnCameraTurnOn?.Invoke(this, new OnCameraToggleEvetArgs(m_cameraState));
                    break;
                
                case CameraState.TurnOn:
                    TurnOffCamera();
                    m_cameraState = CameraState.TurnOff;
                    OnCameraTurnOff?.Invoke(this, new OnCameraToggleEvetArgs(m_cameraState));
                    break;
            }   
        }

        public void TakePicture()
        {
            if (m_currentAnomalyGameObject == null)
            {
                return;
            }
            var playerVision = m_player.PlayerLookingController.PlayerVision;
            var planes = GeometryUtility.CalculateFrustumPlanes(playerVision);
            var anomalyBounds = GetAnomalyBounds();

            if (GeometryUtility.TestPlanesAABB(planes, anomalyBounds))
            {
                LoopManager.Instance.IsAnomalyTaken = true;
            }
        }

        private Bounds GetAnomalyBounds()
        {
            var colliders = m_currentAnomalyGameObject
                .GetComponentsInChildren<Collider>();
            if (colliders.Length == 0)
            {
                return new Bounds(m_currentAnomalyGameObject.transform.position, Vector3.one);
            }
            
            var bounds = colliders[0].bounds;
            foreach (var col in colliders)
            {
                bounds.Encapsulate(col.bounds);
            }
            
            return bounds;
        }

        // ReSharper disable Unity.PerformanceAnalysis
        public IEnumerator TakingPictureProcess()
        {
            if (!m_canTakePicture)
            {
                yield break;
            }
            
            m_player.PlayerSoundEffectHandler.PlaySoundEffect(AudioType.CameraFlash);
            yield return m_cameraFlashLight.FLash();
            TakePicture();
            m_takeCounter--;
            if (m_takeCounter <= 0)
            {
                m_takeCounter = 0;
                m_canTakePicture = false;
            }

            if (m_currentAnomalyGameObject != null)
            {
                if (m_currentAnomalyGameObject.TryGetComponent(out SlenderMan _))
                {
                    Destroy(m_currentAnomalyGameObject);
                    yield return m_player.PlayerJumpScareHandler.ToggleJumpScare();
                }
            }
        }
        
        public void TurnOnCamera()
        {
            if (m_canTakePicture)
            {
                m_cameraUI.SetActive(true);
            }
        }

        public void TurnOffCamera()
        {
            m_cameraUI.SetActive(false);
        }

        public void SetCurrentAnomalyGameObject(GameObject anomalyGameObject)
        {
            m_currentAnomalyGameObject = anomalyGameObject;
        }

        public void ResetTakeCounter()
        {
            m_takeCounter = BASE_TAKE_COUNTER;
        }
    }
}