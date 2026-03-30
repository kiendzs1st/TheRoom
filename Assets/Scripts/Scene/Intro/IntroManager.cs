using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

namespace Scene.Intro
{
    public class IntroManager : MonoBehaviour
    {
        [SerializeField] private VideoPlayer m_videoPlayer;

        private AsyncOperation m_loadOperation;
        private bool m_isVideoFinished;

        private void Start()
        {
            m_loadOperation = SceneManager.LoadSceneAsync("Scenes/StartScene");
            if (m_loadOperation != null) m_loadOperation.allowSceneActivation = false;

            m_videoPlayer.loopPointReached += OnVideoFinished;
        }

        private void OnVideoFinished(VideoPlayer vp)
        {
            m_isVideoFinished = true;
            TryActivateScene();
        }

        private void Update()
        {
            if (m_loadOperation.progress >= 0.9f && m_isVideoFinished)
            {
                m_loadOperation.allowSceneActivation = true;
            }
        }

        private void TryActivateScene()
        {
            if (m_loadOperation.progress >= 0.9f)
            {
                m_loadOperation.allowSceneActivation = true;
            }
        }
    }
}
