using Scene.GameScene.Audio;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using AudioType = Scene.GameScene.Audio.AudioType;

namespace Scene.StartScene
{
    public class EnteringDoor : MonoBehaviour
    {
        private static readonly int OnOpening = Animator.StringToHash("OnOpening");

        [Header("Animator")]
        [SerializeField] private Animator m_animator;

        [Header("Post Processing")]
        [SerializeField] private Volume m_volume;

        private MotionBlur m_motionBlur;

        private void Awake()
        {
            m_volume.gameObject.SetActive(false);
        }

        private void Start()
        {
            m_volume.profile.TryGet(out m_motionBlur);
        }

        // ReSharper disable Unity.PerformanceAnalysis
        public void TriggerAnimation()
        {
            m_animator.SetTrigger(OnOpening);
            AudioManager.Instance.PlaySoundEffect(AudioType.DoorOpening);
        }

        public void EnablePostProcessing()
        {
            m_volume.gameObject.SetActive(true);

            if (m_motionBlur)
            {
                m_motionBlur.intensity.value = 0.8f;
            }
        }

        public float GetAnimationLength()
        {
            return m_animator.GetCurrentAnimatorStateInfo(0).length;
        }
    }
}