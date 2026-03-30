using System.Collections.Generic;
using System.Linq;
using Audio;
using PlayerFolder;
using UnityEngine;
using AudioType = Scene.GameScene.Audio.AudioType;

namespace GameScene.PlayerFolder
{
    // ReSharper disable once InconsistentNaming
    public class Player_PlayerSoundEffectHandler : PlayerComponent
    {
        [Header("Player sound effect list")]
        [SerializeField] private List<AudioData> m_soundEffectList;
        [Header("Audio source prefab")]
        [SerializeField] private GameObject m_audioSourcePrefab;       
        private Dictionary<AudioType, AudioData> m_soundEffectDict;
        private Dictionary<AudioType, AudioSource> m_usingSource;
        private List<AudioSource> m_audioSources;

        private void Awake()
        {
            m_audioSources = new List<AudioSource>();
            m_usingSource = new Dictionary<AudioType, AudioSource>();
            InitSoundEffectDict();
            InitAudioSources();
        }

        private void InitSoundEffectDict()
        {
            m_soundEffectDict = new Dictionary<AudioType, AudioData>();
            foreach (var soundEffect in m_soundEffectList)
            {
                m_soundEffectDict[soundEffect.m_type] = soundEffect;
            }
        }

        private void InitAudioSources()
        {
            var sourceNumber = m_soundEffectList.Count;
            for (int i = 0; i < sourceNumber; i++)
            {
                var sourceObject = Instantiate(m_audioSourcePrefab, transform);
                if (sourceObject.TryGetComponent<AudioSource>(out var audioSource))
                {
                    m_audioSources.Add(audioSource);
                    AudioController.Instance.AddSourceToGroup(audioSource, AudioGroup.Sfx);
                    sourceObject.SetActive(false);
                }
            }
        }

        private AudioSource GetAvailableAudioSource()
        {
            return m_audioSources.FirstOrDefault(x => !x.isPlaying);
        }
        
        public void PlaySoundEffect(AudioType audioType)
        {
            var audioSource = GetAvailableAudioSource();

            if (audioSource == null)
            {
                Debug.LogWarning("No available audio source");
                return;
            }
            audioSource.gameObject.SetActive(true);
            if (!m_soundEffectDict.TryGetValue(audioType, out var data))
            {
                Debug.LogWarning($"Audio not found: {audioType}");
                return;
            }
            
            audioSource.clip = data.m_clip;
            audioSource.Play();
            audioSource.loop = (audioType == AudioType.Walking);
            m_usingSource[audioType] = audioSource;
        }

        public void StopSoundEffect(AudioType audioType)
        {
            if (!m_usingSource.TryGetValue(audioType, out var audioSource))
            {
                Debug.LogWarning("Audio not playing");
                return;
            }
            
            if (!audioSource.isPlaying)
            {
                Debug.LogWarning("Sound effect not playing");
            }
            
            audioSource.Stop();
            audioSource.clip = null;
            audioSource.gameObject.SetActive(false);
            m_usingSource.Remove(audioType);
        }
    }
}