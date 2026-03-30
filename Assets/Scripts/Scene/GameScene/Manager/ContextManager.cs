using GameScene.PlayerFolder;
using Menu.Menu;
using UnityEngine;

namespace GameScene.Manager
{
    public class ContextManager : MonoBehaviour
    {
        public static ContextManager Instance {get; private set;}

        [Header("Player reference")]
        [SerializeField] private Player m_player;
        
        private void Awake()
        {
            Instance = this;
            ControlSettingTools.Initialize();
        }

        public Player GetPlayer()
        {
            return m_player;
        }
    }
}