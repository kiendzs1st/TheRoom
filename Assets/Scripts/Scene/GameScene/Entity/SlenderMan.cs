using System.Collections;
using GameScene.PlayerFolder;
using PlayerFolder;
using UnityEngine;

namespace Entity
{
    public class SlenderMan : MonoBehaviour, IPlayerAware
    {
        private const float WAIT_DURATION = 1f;
        
        [Header("SlenderMan Head")]
        [SerializeField] protected Transform m_head;
        [Header("Audio Source Prefab")]
        [SerializeField] protected Transform m_audioSourcePrefab;
        [Header("Audio Clips")]
        [SerializeField] protected AudioClip m_startClip;
        
        private Player m_player;
        private AudioSource m_audioSource;

        private void Awake()
        {
            InitAudioSource();
        }

        private void Start()
        {
            StartCoroutine(PlayStartSoundEffect(m_startClip));
        }

        private void Update()
        {
            HandleSlenderManHead();
        }

        private void PlaySpecificSound(AudioClip clip)
        {
            if (m_audioSource is null)
            {
                Debug.LogWarning("AudioSource is null");
                return;
            }
            
            if (!m_audioSource.isPlaying)
            {
                m_audioSource.clip = clip;
                m_audioSource.Play();
            }
        }

        private void HandleSlenderManHead()
        {
            if (!m_player)
            {
                return;
            }

            if (IsPlayerInFront())
            {
                m_head.LookAt(m_player.transform);
            }
        }

        private bool IsPlayerInFront()
        {
            var direction = (m_player.transform.position -  transform.position).normalized;
            var dot = Vector3.Dot(transform.forward, direction);
            return dot > 0;
        }

        protected void InitAudioSource()
        {
            var source = Instantiate(m_audioSourcePrefab, transform);
            if (source.TryGetComponent(out AudioSource audioSource))
            {
                m_audioSource = audioSource;
                audioSource.playOnAwake = false;
                audioSource.loop = false;
            }
        }

        // ReSharper disable Unity.PerformanceAnalysis
        protected IEnumerator PlayStartSoundEffect(AudioClip clip)
        {
            yield return new WaitForSeconds(WAIT_DURATION);
            PlaySpecificSound(clip);
        }
        
        public void SetPlayer(Player player)
        {
            m_player = player;
        }
    }
}
