using GameScene.PlayerFolder;
using Interaction;
using PlayerFolder;
using UnityEngine;

namespace InteractableObject
{
    public abstract class InteractableObject : MonoBehaviour, ICanInteract
    {
        public virtual void OnInteraction(Player player)
        {
        }

        public void OnInteractionEnter(Player player)
        {
            player.PlayerInteractionUIHandler.ShowButtonUI();
        }

        public void OnInteractionExit(Player player)
        {
            player.PlayerInteractionUIHandler.HideButtonUI();
        }
    }
}