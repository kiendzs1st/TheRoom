using GameScene.Manager;
using GameScene.PlayerFolder;
using Interaction;
using Manager;
using PlayerFolder;
using Scene.GameScene.Manager;

namespace Furniture
{
    public class Door : InteractableObject.InteractableObject
    {
        private const InteractedObjectType INTERACTED_OBJECT_TYPE = InteractedObjectType.Anomaly;
        
        public override void OnInteraction(Player player)
        {
            base.OnInteraction(player);
            LoopManager.Instance.ToggleLoop(INTERACTED_OBJECT_TYPE);
        }
    }
}
