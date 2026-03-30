using UnityEngine;

namespace Entity
{
    public class SneakingSlenderman : SlenderMan
    {
        private static readonly int CanWaving = Animator.StringToHash(CAN_WAVING);
        private const string CAN_WAVING = "CanWaving";
        
        private Animator m_animator;

        private void Awake()
        {
            m_animator = GetComponentInChildren<Animator>();
            InitAudioSource();
        }

        private void Start()
        {
            StartCoroutine(PlayStartSoundEffect(m_startClip));
        }

        private void Update()
        {
            m_animator.SetBool(CanWaving, true);
        }
    
    }
}