using GameScene.PlayerFolder;
using PlayerFolder;

namespace Interaction
{
    public interface ICanInteract
    {
        void OnInteraction(Player player);
        void OnInteractionEnter(Player player);
        void OnInteractionExit(Player player);
    }
}