using System.Collections;
using TMPro;
using UnityEngine;

namespace Scene.GameScene.UI
{
    public class FPSDisplay : MonoBehaviour
    {
        public TextMeshProUGUI m_fpsText;

        private void Start()
        {
            StartCoroutine(UpdateFPS());
        }

        private IEnumerator UpdateFPS()
        {
            while (true)
            {
                float fps = 1.0f / Time.unscaledDeltaTime;
            
                m_fpsText.text = string.Format("{0:0.} FPS", fps);

                yield return new WaitForSecondsRealtime(1.0f);
            }
            // ReSharper disable once IteratorNeverReturns
        }
    }
}