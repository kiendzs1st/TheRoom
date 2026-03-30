using Audio;
using UnityEngine;

namespace Scene.StartScene
{
    public class MainMenu : MonoBehaviour
    {
        private AudioSource m_audioSource;

        private void Awake()
        {
            m_audioSource = GetComponent<AudioSource>();
            AudioController.Instance.AddSourceToGroup(m_audioSource, AudioGroup.Music);
            m_audioSource.loop = true;
            m_audioSource.Play();
        }
    }
}
