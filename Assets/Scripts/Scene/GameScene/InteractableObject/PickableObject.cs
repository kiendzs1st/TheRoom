using GameScene.PlayerFolder;
using Interaction;
using Scene.GameScene.Audio;
using UnityEngine;
using AudioType = Scene.GameScene.Audio.AudioType;

namespace GameScene.InteractableObject
{
    public abstract class PickableObject : MonoBehaviour, ICanInteract
    {
        [Header("Outline visual")]
        [SerializeField] private GameObject m_outliner;

        private void Awake()
        {
            m_outliner.SetActive(false);
        }

        public virtual void OnInteraction(Player player)
        {
            AudioManager.Instance.PlaySoundEffect(AudioType.PickUp);
        }

        public void OnInteractionEnter(Player player)
        {
            m_outliner.SetActive(true);
        }

        public void OnInteractionExit(Player player)
        {
            m_outliner.SetActive(false);
        }
    }
}