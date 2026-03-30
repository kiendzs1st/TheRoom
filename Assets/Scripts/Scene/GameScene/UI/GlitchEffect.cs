using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace UI
{
    public class GlitchEffect : MonoBehaviour
    {
        private static readonly int NoiseAmount = Shader.PropertyToID("_NoiseAmount");
        private static readonly int GlitchStrength = Shader.PropertyToID("_GlitchStrength");
        private static readonly int ScanlineStrength = Shader.PropertyToID("_ScanlineStrength");
        
        [Header("Glitch")]
        [SerializeField] private Material m_glitchMaterial;

        [Header("Glitch Settings")]
        [SerializeField] private float m_noiseAmount;
        [SerializeField] private float m_glitchStrength;
        [SerializeField] private float m_scanLineStrength;

        private void Update()
        {
            if (!m_glitchMaterial) return;

            m_glitchMaterial.SetFloat(NoiseAmount, m_noiseAmount);
            m_glitchMaterial.SetFloat(GlitchStrength, m_glitchStrength);
            m_glitchMaterial.SetFloat(ScanlineStrength, m_scanLineStrength);
        }
    }
}