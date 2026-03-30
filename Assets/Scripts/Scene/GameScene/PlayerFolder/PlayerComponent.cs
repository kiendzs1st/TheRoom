using GameScene.PlayerFolder;
using UnityEngine;

namespace PlayerFolder
{
    public abstract class PlayerComponent : MonoBehaviour
    {
        [Header("PlayerRoot")]
        [SerializeField] protected Player m_player;
    }
}