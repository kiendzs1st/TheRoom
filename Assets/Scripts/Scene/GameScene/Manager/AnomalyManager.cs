using System.Collections.Generic;
using System.Linq;
using AnomalyFolder;
using GameScene.Manager;
using GameScene.PlayerFolder;
using PlayerFolder;
using Scene.GameScene.Manager;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Manager
{
    public class AnomalyManager : MonoBehaviour
    {
        [SerializeField] private List<Anomaly> m_anomaliesList;

        public static AnomalyManager Instance { get; private set; }
        
        private readonly List<Anomaly> m_existedAnomalies = new();

        private Anomaly m_previousAnomaly;
        private Anomaly m_currentAnomaly;
        private Player m_player;
        
        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            m_player = ContextManager.Instance.GetPlayer();
        }

        private Anomaly GetAnomaly()
        {
            var available = m_anomaliesList
                .Except(m_existedAnomalies)
                .ToList();

            if (available.Count == 0)
            {
                m_existedAnomalies.Clear();
                available = m_anomaliesList;
            }

            int totalWeight = available.Sum(a => a.AnomalyWeight);
            int randomValue = Random.Range(0, totalWeight);

            int cumulative = 0;

            foreach (var anomaly in available)
            {
                cumulative += anomaly.AnomalyWeight;

                if (randomValue < cumulative)
                {
                    m_existedAnomalies.Add(anomaly);
                    return anomaly;
                }
            }

            return null;
        }

        public void ExecuteAnomaly()
        {
            if (m_previousAnomaly != null)
            {
                m_previousAnomaly.TurnOff();
            }
            m_currentAnomaly = GetAnomaly();
            Debug.Log(m_currentAnomaly.name);

            if (m_currentAnomaly.AnomalyType == AnomalyType.Normal
                && m_previousAnomaly != null)
            {
                m_previousAnomaly.TurnOff();
            }
            
            var anomalyType = m_currentAnomaly.AnomalyType;
            LoopManager.Instance.IsAnomalyActive = anomalyType switch
            {
                AnomalyType.Normal => false,
                _ => true
            };
            
            m_currentAnomaly.TurnOn();
            m_previousAnomaly = m_currentAnomaly;
            m_player.PlayerCameraHandler.SetCurrentAnomalyGameObject(m_currentAnomaly.GetCurrentAnomalyObject());
        }
    }
}