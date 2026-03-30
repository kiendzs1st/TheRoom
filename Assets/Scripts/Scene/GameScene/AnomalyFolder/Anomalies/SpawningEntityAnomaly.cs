using System;
using System.Collections.Generic;
using Entity;
using GameScene.Manager;
using Manager;
using UnityEngine;
using UnityEngine.Serialization;

namespace AnomalyFolder.Anomalies
{
    public class SpawningEntityAnomaly : Anomaly
    {
        [Header("Spawning Entity")]
        [SerializeField] private List<SpawningEntityData> m_spawningList;
        
        private readonly HashSet<SpawningEntityData> m_existingAnomalyObjects = new();

        private Transform m_currentEntityPrefab;
        private Transform m_spawnPosition;
        private GameObject m_currentEntity;
        
        private void Awake()
        {
            AnomalyType = AnomalyType.Spawning;
            AnomalyWeight = 5;
        }

        private void SpawnEntity()
        {
            var chosenPair = 
                GetRandomUnique(m_spawningList, m_existingAnomalyObjects);
            m_currentEntityPrefab = chosenPair.m_entityPrefab;
            m_spawnPosition = chosenPair.m_spawnPosition;
        }

        public override void TurnOn()
        {
            SpawnEntity();
            if (m_currentEntityPrefab == null
                || m_spawnPosition == null)
            {
                Debug.LogWarning("Spawning Entity has not been initialized.");
                return;
            }
            
            m_currentEntity = Instantiate(m_currentEntityPrefab, m_spawnPosition).gameObject;
            if (m_currentEntity.TryGetComponent(out IPlayerAware playerAware))
            {
                playerAware.SetPlayer(ContextManager.Instance.GetPlayer());
            }
        }

        public override void TurnOff()
        {
            if (m_currentEntityPrefab == null
                || m_spawnPosition == null)
            {
                Debug.LogWarning("Spawning Entity has not been initialized.");
                return;
            }
            
            Destroy(m_currentEntity);
            m_currentEntity = null;
            m_spawnPosition = null;
        }

        public override GameObject GetCurrentAnomalyObject()
        {
            return m_currentEntity;
        }
    }

    [Serializable]
    public class SpawningEntityData
    {
        [FormerlySerializedAs("EntityPrefab")]
        public Transform m_entityPrefab;
        [FormerlySerializedAs("SpawnPosition")]
        public Transform m_spawnPosition;
    }
}