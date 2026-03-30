using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace Scene.EndScene
{
    public class LightingToggle : MonoBehaviour
    {

        public GameObject m_background;
        
        private bool isDark = false;

        void Update()
        {
            if (Keyboard.current.tKey.wasPressedThisFrame)
            {
                ToggleLighting();
            }
        }

        void ToggleLighting()
        {
            isDark = !isDark;

            if (isDark)
            {
                RenderSettings.ambientMode = AmbientMode.Flat;

                RenderSettings.ambientLight = Color.black;

                RenderSettings.subtractiveShadowColor = Color.black;
                
                m_background.SetActive(true);

                Debug.Log("Lighting: DARK MODE");
            }
            else
            {
                RenderSettings.ambientMode = AmbientMode.Skybox;

                RenderSettings.subtractiveShadowColor = Color.gray;
                
                m_background.SetActive(false);

                Debug.Log("Lighting: NORMAL MODE");
            }
        }
    }
}