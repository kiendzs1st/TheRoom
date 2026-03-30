using UnityEngine;

namespace AnomalyFolder.Anomalies
{
    public class NormalAnomaly : Anomaly
    {
        private void Awake()
        {
            AnomalyType = AnomalyType.Normal;
            AnomalyWeight = 5;
        }

        public override void TurnOn()
        {
        }

        public override void TurnOff()
        {
        }

        public override GameObject GetCurrentAnomalyObject()
        {
            return null;
        }
    }
}