using System;
using UnityEngine;
using AudioType = Scene.GameScene.Audio.AudioType;

namespace Audio
{
    [Serializable]
    public class AudioData
    {
        public AudioClip m_clip;
        public AudioType m_type;
        [Range(0, 1)]
        public float m_volume;
    }
}