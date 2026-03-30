using Unity.Cinemachine;
using UnityEngine;

namespace Scene.StartScene
{
    public class CameraHandler : MonoBehaviour
    {
        [Header("Cameras")]
        [SerializeField] private CinemachineCamera m_normalCamera;
        [SerializeField] private CinemachineCamera m_enteringCamera;
        [SerializeField] private CinemachineCamera m_endCamera;

        private const int ACTIVE = 10;
        private const int INACTIVE = 0;
        
        private AudioSource m_audioSource;

        private void Awake()
        {
            SetActiveCamera(m_normalCamera);
            m_audioSource = GetComponent<AudioSource>();
            m_audioSource.gameObject.SetActive(false);
        }

        private void SetActiveCamera(CinemachineCamera target)
        {
            m_normalCamera.Priority = INACTIVE;
            m_enteringCamera.Priority = INACTIVE;

            target.Priority = ACTIVE;
        }

        public void SwitchToEnteringCamera()
        {
            SetActiveCamera(m_enteringCamera);
        }

        // ReSharper disable Unity.PerformanceAnalysis
        public void SwitchToEndCamera()
        {
            m_audioSource.gameObject.SetActive(true);
            m_audioSource.Play();
            m_audioSource.volume = 1;
            SetActiveCamera(m_endCamera);
        }
    }
}