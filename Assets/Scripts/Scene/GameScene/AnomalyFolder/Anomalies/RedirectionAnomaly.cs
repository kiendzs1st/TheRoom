using System.Collections.Generic;
using UnityEngine;

namespace AnomalyFolder.Anomalies
{
    public class RedirectionAnomaly : Anomaly
    {
        [Header("Moving object List")]
        [SerializeField] private List<GameObject> m_movingObjectList;
        
        private readonly HashSet<GameObject> m_existingAnomalyObjects = new();
        private GameObject m_currentAnomalyObject;
        private Vector3 m_baseForward;
            
        private void Awake()
        {
            AnomalyType = AnomalyType.Redirection;
            AnomalyWeight = 20;
        }

        public override void TurnOn()
        {
            GetAnomalyObject();
            if (m_currentAnomalyObject == null)
            {
                return;
            }
            
            var angle = Random.Range(-90f, 90f);

            var direction = Quaternion.Euler(0, angle, 0) * m_baseForward;
            m_currentAnomalyObject.transform.forward = direction;
        }

        public override void TurnOff()
        {
            if (m_currentAnomalyObject == null)
            {
                return;
            }
            
            m_currentAnomalyObject.transform.forward = m_baseForward;
        }

        public override GameObject GetCurrentAnomalyObject()
        {
            return m_currentAnomalyObject;
        }

        private void GetAnomalyObject()
        {
            m_currentAnomalyObject =
                GetRandomUnique(m_movingObjectList, m_existingAnomalyObjects);

            if (m_currentAnomalyObject != null)
            {
                m_baseForward = m_currentAnomalyObject.transform.forward;
            }
        }
    }
}