using System.Collections.Generic;
using GameScene.PlayerFolder;
using PlayerFolder;
using UnityEngine;

namespace AnomalyFolder.Anomalies
{
    public class DisappearedAnomaly : Anomaly
    {
        [Header("Disappeared Object")] 
        [SerializeField] private List<GameObject> m_disappearedObjectList;
        [Header("Player")]
        [SerializeField] private Player m_player;
        
        private readonly HashSet<GameObject> m_existedObjectSet = new();

        private void Awake()
        {
            AnomalyType =  AnomalyType.Disappeared;
            AnomalyWeight = 20;
        }

        private GameObject m_currentDisappearedObject;
        private GameObject m_currentDisappearedObjectVisual;
        public override void TurnOn()
        {
            m_currentDisappearedObjectVisual = GetObjectVisual();
            if (m_currentDisappearedObjectVisual == null)
            {
                return;
            }
            m_currentDisappearedObjectVisual.SetActive(false);
            DisableCollisionWithDisappearedObject();
        }

        public override void TurnOff()
        {
            if (m_currentDisappearedObjectVisual == null)
            {
                return;
            }
            m_currentDisappearedObjectVisual.SetActive(true);
            EnableCollisionWithDisappearedObject();
        }

        private void DisableCollisionWithDisappearedObject()
        {
            if (m_currentDisappearedObject == null)
            {
                return;
            }
            
            Physics.IgnoreCollision(m_currentDisappearedObject.GetComponent<Collider>()
                , m_player.GetComponent<Collider>(), true);
        }

        private void EnableCollisionWithDisappearedObject()
        {
            if (m_currentDisappearedObject == null)
            {
                return;
            }
            
            Physics.IgnoreCollision(m_currentDisappearedObject.GetComponent<Collider>()
            , m_player.GetComponent<Collider>(), false);
        }

        private GameObject GetChosenAnomalyObject()
        {
            return GetRandomUnique(m_disappearedObjectList, m_existedObjectSet);
        }

        private GameObject GetObjectVisual()
        {
            m_currentDisappearedObject = GetChosenAnomalyObject();
            if (m_currentDisappearedObject == null)
            {
                return null;
            }
            var visual 
                = m_currentDisappearedObject.GetComponentInChildren<MeshRenderer>().gameObject;
            return visual;
        }

        public override GameObject GetCurrentAnomalyObject()
        {
            return m_currentDisappearedObject;
        }

    }
}