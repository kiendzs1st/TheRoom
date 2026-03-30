using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

namespace AnomalyFolder.Anomalies
{
    public class VideoAnomaly : Anomaly
    {
        [Header("Appeared Objects")]
        [SerializeField] private List<GameObject> m_appearedAnomalyObjects;
        
        private readonly HashSet<GameObject> m_existedAnomalyObjects = new();
        private GameObject m_currentAnomalyObject;
        private VideoPlayer m_videoPlayer;

        private void Awake()
        {
            AnomalyType = AnomalyType.Appeared;
            AnomalyWeight = 10;
        }

        private void GetAnomalyObjects()
        {
            if (m_videoPlayer != null)
            {
                m_videoPlayer.loopPointReached -= OnVideoEnd;
            }

            m_currentAnomalyObject = GetRandomUnique(m_appearedAnomalyObjects, m_existedAnomalyObjects);

            if (m_currentAnomalyObject != null &&
                m_currentAnomalyObject.TryGetComponent(out VideoPlayer videoPlayer))
            {
                m_videoPlayer = videoPlayer;

                m_videoPlayer.loopPointReached += OnVideoEnd;
            }
        }

        private void OnVideoEnd(VideoPlayer vp)
        {
            vp.Stop();
        }

        public override void TurnOn()
        {
            GetAnomalyObjects();

            if (m_currentAnomalyObject != null && m_videoPlayer != null)
            {
                m_currentAnomalyObject.SetActive(true);

                m_videoPlayer.Stop();

                m_videoPlayer.Play();
            }
        }

        public override void TurnOff()
        {
            if (m_currentAnomalyObject != null && m_videoPlayer != null)
            {
                m_videoPlayer.Stop();
                m_currentAnomalyObject.SetActive(false);
            }
        }

        public override GameObject GetCurrentAnomalyObject()
        {
            return m_currentAnomalyObject;
        }
    }
}