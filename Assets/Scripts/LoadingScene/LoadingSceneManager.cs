using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LoadingScene
{
    public class LoadingSceneManager : MonoBehaviour
    {
        [Header("Progress slider")]
        [SerializeField] private Slider m_sliderProgress;
        [Header("Loading text")]
        [SerializeField] private TextMeshProUGUI m_loadingText;
        [Header("Scene loading")]
        [SerializeField] private SceneName m_sceneName;

        private readonly string m_baseText = "Loading";
        private int m_dotCount;

        private void Start()
        {
            StartCoroutine(LoadGameScene());
            StartCoroutine(AnimateLoadingText());
        }

        private IEnumerator LoadGameScene()
        {
            var sceneName = m_sceneName switch
            {
                SceneName.Start => "GameScene",
                SceneName.End => "EndScene",
                _ => ""
            };
            var operation = SceneManager.LoadSceneAsync(sceneName);
            while (operation is { isDone: false })
            {
                float progressValue = Mathf.Clamp01(operation.progress / .9f);
                m_sliderProgress.value = progressValue;
                yield return null;
            }
        }

        private IEnumerator AnimateLoadingText()
        {
            while (true)
            {
                m_dotCount = (m_dotCount + 1) % 4;
                m_loadingText.text = m_baseText + new string('.', m_dotCount);

                yield return new WaitForSeconds(0.5f); 
            }
            // ReSharper disable once IteratorNeverReturns
        }
    }

    public enum SceneName
    {
        Start,
        End
    }
}
