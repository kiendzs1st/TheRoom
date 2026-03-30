using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class CameraFlashLight : MonoBehaviour
    {
        private const float FLASH_LIGHT_DURATION = 0.1f;
        
        [Header("Flash Light")]
        [SerializeField] private Image m_flashLight;

        public IEnumerator FLash()
        {

            var time = 0f;
            var color = m_flashLight.color;
            while (time < FLASH_LIGHT_DURATION)
            {
                time += Time.deltaTime;
                color.a = Mathf.Lerp(0f, 1f, time / FLASH_LIGHT_DURATION);
                m_flashLight.color = color;
                yield return null;
            }
            
            time = 0f;
            while (time < FLASH_LIGHT_DURATION)
            {
                time += Time.deltaTime;
                color.a = Mathf.Lerp(1f, 0f, time /  FLASH_LIGHT_DURATION);
                m_flashLight.color = color;
                yield return null;
            }
        }
    }
}