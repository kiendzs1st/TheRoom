using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace AnomalyFolder.Anomalies
{
    public class ReplacementAnomaly : Anomaly
    {
        [Header("Replacement list")]
        [SerializeField]
        private List<ReplacementPair> m_anomaliesReplacement;

        private readonly HashSet<ReplacementPair> m_existedReplacements = new();
        
        private GameObject m_currentOriginalObject;
        private GameObject m_currentReplacementObject;
        
        private void Awake()
        {
            AnomalyType = AnomalyType.Replacement;
            AnomalyWeight = 20;
        }

        private void GetCurrentReplacementAnomaly()
        {
            var chosenPair =
                GetRandomUnique(m_anomaliesReplacement, m_existedReplacements);
            m_existedReplacements.Add(chosenPair);

            if (chosenPair != null)
            {
                m_currentOriginalObject = chosenPair.m_originalObject;
                m_currentReplacementObject = chosenPair.m_replacementObject;
            }
        }

        public override void TurnOn()
        {
            GetCurrentReplacementAnomaly();
            if (m_currentReplacementObject == null
                || m_currentOriginalObject == null)
            {
                Debug.Log("There is no anomaly selected");
            }
            
            m_currentReplacementObject.SetActive(true);
            m_currentOriginalObject.SetActive(false);
        }

        public override void TurnOff()
        {
            if (m_currentReplacementObject == null
                || m_currentOriginalObject == null)
            {
                Debug.Log("No anomaly selected");
            }
            
            m_currentReplacementObject.SetActive(false);
            m_currentOriginalObject.SetActive(true);
        }

        public override GameObject GetCurrentAnomalyObject()
        {
            return m_currentReplacementObject;
        }
    }

    [Serializable]
    public class ReplacementPair
    {
        [FormerlySerializedAs("original")]
        public GameObject m_originalObject;
        [FormerlySerializedAs("replacement")]
        public GameObject m_replacementObject;
    }
}