using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ScreenFade : MonoBehaviour
    {
        private const float FADE_DURATION = 0.75f;
        
        [Header("Black background")]
        [SerializeField] private Image m_background;

        public IEnumerator FadeToBlack()
        {
            var time = 0f;
            var color = m_background.color;

            while (time < FADE_DURATION)
            {
                time += Time.deltaTime;
                color.a = Mathf.Lerp(0f, 1f, time / FADE_DURATION);
                m_background.color = color;
                yield return null;
            }
        }

        public IEnumerator FadeFromBlack()
        {
            var time = 0f;
            var color = m_background.color;

            while (time < FADE_DURATION)
            {
                time += Time.deltaTime;
                color.a = Mathf.Lerp(1f, 0f, time / FADE_DURATION);
                m_background.color = color;
                yield return null;
            }
        }
    }
}
