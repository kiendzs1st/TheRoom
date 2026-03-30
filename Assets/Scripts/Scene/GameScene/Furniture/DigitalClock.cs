using TMPro;
using UnityEngine;

namespace Furniture
{
    public class DigitalClock : MonoBehaviour
    {
        [Header("Time")]
        [SerializeField] private TextMeshProUGUI m_timeText;

        public void SetTimeText(int loopCount)
        {
            string time = "0" + loopCount + ":00";
            m_timeText.text = time;
        }
    }
}