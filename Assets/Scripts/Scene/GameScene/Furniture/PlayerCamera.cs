using GameScene.InteractableObject;
using GameScene.PlayerFolder;
using InteractableObject;
using PlayerFolder;

namespace Furniture
{
    public class PlayerCamera : PickableObject
    {
        public override void OnInteraction(Player player)
        {
            base.OnInteraction(player);
            player.PlayerCameraHandler.IsCameraPickedUp = true;
            gameObject.SetActive(false);
        }
    }
}