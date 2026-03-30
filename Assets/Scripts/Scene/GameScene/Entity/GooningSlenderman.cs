using UnityEngine;

namespace Entity
{
    public class GooningSlenderman : SlenderMan
    {
        private static readonly int CanGoon = Animator.StringToHash("CanGoon");
        
        [Header("Monitor UI")]
        [SerializeField] private GameObject m_monitorUI;
        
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
            m_animator.SetBool(CanGoon, true);
        }
    }
}
