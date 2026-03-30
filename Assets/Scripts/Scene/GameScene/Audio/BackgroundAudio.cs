using UnityEngine;

namespace Audio
{
    public class BackgroundAudio : MonoBehaviour
    {
        [Header("Audio data")]
        [SerializeField] private AudioData m_audioData;
        
        private AudioSource m_audioSource;
        
        private void Awake()
        {
            m_audioSource = GetComponent<AudioSource>();
            Play();
        }

        public void Play()
        {
            m_audioSource.clip = m_audioData.m_clip;
            m_audioSource.volume = m_audioData.m_volume;
            m_audioSource.Play();
            m_audioSource.loop = true;
        }

        public void Stop()
        {
            m_audioSource.loop = false;
            m_audioSource.Stop();
        }
    }
}
