using System.Collections.Generic;
using AnomalyFolder;
using AnomalyFolder.AnomalyObject;
using UnityEngine;

namespace Scene.GameScene.AnomalyFolder.Anomalies
{
    public class RotatedAnomaly : Anomaly
    {
        [Header("Rotated Object")]
        [SerializeField] protected List<RotatedObject> m_rotatedObjects;
        
        private readonly HashSet<RotatedObject> m_existedRotatedObjects = new();
        private RotatedObject m_chosenRotatedObject;
        private bool m_objectMoveStatus;
        private float m_baseRotationSpeed;
        private Quaternion m_baseRotation;
        
        private void Awake()
        {
            AnomalyType = AnomalyType.Rotated;
            AnomalyWeight = 20;
        }

        public override void TurnOn()
        {
            m_chosenRotatedObject
                = GetRandomUnique(m_rotatedObjects, m_existedRotatedObjects);
            if (m_chosenRotatedObject != null)
            {
                m_objectMoveStatus = m_chosenRotatedObject.m_canMove;
                m_baseRotation = m_chosenRotatedObject.transform.rotation;
                if (m_objectMoveStatus)
                {
                    m_baseRotationSpeed = m_chosenRotatedObject.RotationSpeed;
                    m_chosenRotatedObject.RotationSpeed /= 1.5f;
                }
                else
                {
                    m_chosenRotatedObject.m_canMove = !m_objectMoveStatus;
                }
            }
        }

        public override void TurnOff()
        {
            if (m_chosenRotatedObject != null)
            {
                m_chosenRotatedObject.RotationSpeed = m_baseRotationSpeed;
                m_chosenRotatedObject.m_canMove = m_objectMoveStatus;
                m_chosenRotatedObject.transform.rotation = m_baseRotation;
            }
        }

        public override GameObject GetCurrentAnomalyObject()
        {
            return m_chosenRotatedObject.gameObject;
        }
    }
}