using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AnomalyFolder
{
    public abstract class Anomaly : MonoBehaviour
    {
        public AnomalyType AnomalyType { get; protected set; }
        
        public int AnomalyWeight { get; protected set; }
        
        protected T GetRandomUnique<T>(List<T> source, HashSet<T> usedSet)
        {
            if (usedSet.Count == source.Count)
            {
                usedSet.Clear();
            }

            var available = source
                .Except(usedSet)
                .ToList();

            var chosen = available.Count > 0
                ? available[Random.Range(0, available.Count)]
                : default;

            if (chosen != null)
                usedSet.Add(chosen);

            return chosen;
        }

        public abstract void TurnOn();
        public abstract void TurnOff();
        public abstract GameObject GetCurrentAnomalyObject();
    }
}