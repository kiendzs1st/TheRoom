using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

namespace Scene.GameScene.Manager
{
    public class EndVideoManager : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float m_startDelay = 1.2f;

        [Header("End video")]
        [SerializeField] private VideoPlayer m_videoPlayer;

        [Header("Black Screen")]
        [SerializeField] private GameObject m_blackScreen;

        private void Awake()
        {
            m_videoPlayer.playOnAwake = false;
            m_videoPlayer.Prepare();
        }

        private void Start()
        {
            m_videoPlayer.loopPointReached += OnVideoEnd;
            
            StartCoroutine(PlayVideoRoutine());
        }

        private IEnumerator PlayVideoRoutine()
        {
            while (!m_videoPlayer.isPrepared)
            {
                yield return null;
            }

            yield return new WaitForSeconds(m_startDelay);

            if (m_blackScreen)
            {
                m_blackScreen.SetActive(false);
            }

            m_videoPlayer.Play();
        }

        private void OnVideoEnd(VideoPlayer vp)
        {
            SceneManager.LoadScene("Scenes/StartScene");
        }

        private void OnDestroy()
        {
            m_videoPlayer.loopPointReached -= OnVideoEnd;
        }
    }
}