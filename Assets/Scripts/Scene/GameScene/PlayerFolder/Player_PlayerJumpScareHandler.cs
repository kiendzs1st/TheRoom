using System.Collections;
using Enum;
using GameScene.Manager;
using UnityEngine;
using UnityEngine.Video;

namespace PlayerFolder
{
    // ReSharper disable once InconsistentNaming
    public class Player_PlayerJumpScareHandler : PlayerComponent
    {
        [Header("Jumpscare UI")]
        [SerializeField] private GameObject m_jumpscare;

        private const float DURATION = 2.2f;
        private VideoPlayer m_videoPlayer;

        private void Awake()
        {
            m_jumpscare.SetActive(false);
        }

        private void Start()
        {
            m_videoPlayer = m_jumpscare.GetComponentInChildren<VideoPlayer>();

            m_videoPlayer.playOnAwake = false;
            m_videoPlayer.waitForFirstFrame = true;
        }

        public IEnumerator ToggleJumpScare()
        {
            yield return StartCoroutine(TurnOn());

            yield return new WaitForSeconds(DURATION);

            TurnOff();
        }

        private IEnumerator TurnOn()
        {
            m_jumpscare.SetActive(true);

            m_videoPlayer.Stop();

            m_videoPlayer.Prepare();

            while (!m_videoPlayer.isPrepared)
                yield return null;

            m_videoPlayer.Play();

            m_player.PlayerLookingController.ForceTurnOffCamera();
            m_player.PlayerCameraHandler.TurnOffCamera();
            GameInputManager.Instance.LockPlayerInput();
        }

        private void TurnOff()
        {
            m_videoPlayer.Stop();
            m_jumpscare.SetActive(false);

            GameInputManager.Instance.UnlockPlayerInput();
            m_player.PlayerLookingController.TurnOnCursor();
            m_player.PlayerCameraHandler.CameraState = CameraState.TurnOff;
            m_player.PlayerInteractionHandler.SetCameraState(
                m_player.PlayerCameraHandler.CameraState);
        }
    }
}