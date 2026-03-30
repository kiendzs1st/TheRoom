using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Audio;
using UnityEngine;

namespace Scene.GameScene.Audio
{
    public class AudioManager : MonoBehaviour
    {
        private const int SOURCE_NUMBER = 10;
        
        [Header("Audio Source Prefab")]
        [SerializeField] private Transform m_audioSourcePrefab;
        [Header("Audio Data list")]
        [SerializeField] private List<AudioData> m_audioDataList;
        [Header("Audio Source Storage")]
        [SerializeField] private Transform m_audioSourceStorage;
        
        private readonly List<AudioSource> m_audioSources = new();
        private readonly Dictionary<AudioType, AudioData> m_audioDataDictionary = new();
        
        public static AudioManager Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
            
            InitAudioSources();
            InitAudioDataDictionary();
        }

        private void InitAudioSources()
        {
            for (var i = 0; i < SOURCE_NUMBER; i++)
            {
                var source = Instantiate(m_audioSourcePrefab, m_audioSourceStorage);
                if (source.TryGetComponent(out AudioSource audioSource))
                {
                    m_audioSources.Add(audioSource);
                    audioSource.gameObject.SetActive(false);
                }
            }
        }

        private void InitAudioDataDictionary()
        {
            foreach (var audioData in m_audioDataList)
            {
                m_audioDataDictionary[audioData.m_type] = audioData;
            }
        }

        private AudioSource GetAvailableAudioSource()
        {
            return m_audioSources.FirstOrDefault(source => !source.isPlaying);
        }

        public void PlaySoundEffect(AudioType audioType)
        {
            var audioSource = GetAvailableAudioSource();
            if (audioSource == null)
            {
                audioSource = m_audioSources[0];
            }
            
            audioSource.gameObject.SetActive(true);
            AudioController.Instance.AddSourceToGroup(audioSource, AudioGroup.Sfx);
            if (!m_audioDataDictionary.TryGetValue(audioType, out var data))
            {
                Debug.LogWarning($"Audio not found: {audioType}");
                return;
            }
            var clip = data.m_clip;
            var volume = data.m_volume;
            
            audioSource.loop = false;
            audioSource.pitch = 1f;
            
            audioSource.clip = clip;
            audioSource.volume = volume;
            audioSource.Play();
            
            StartCoroutine(DetachWhenDone(audioSource));
        }
        
        private IEnumerator DetachWhenDone(AudioSource source)
        {
            yield return new WaitWhile(() => source.isPlaying);

            source.outputAudioMixerGroup = null;
            source.gameObject.SetActive(false);
        }
    }
}
