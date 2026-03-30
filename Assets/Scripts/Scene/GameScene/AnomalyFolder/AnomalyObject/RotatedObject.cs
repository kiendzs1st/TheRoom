using UnityEngine;

namespace AnomalyFolder.AnomalyObject
{
    public class RotatedObject : MonoBehaviour
    {
        [Header("Rotation speed")]
        [Range(3f, 100f)]
        [SerializeField] private float m_rotationSpeed;
        public float RotationSpeed
        {
            get => m_rotationSpeed;
            set => m_rotationSpeed = value;
        }

        public bool m_canMove;

        private void Update()
        {
            HandleObjectMovement();
        }

        private void HandleObjectMovement()
        {
            if (!m_canMove)
            {
                return;
            }
            
            transform.Rotate(Vector3.up * (m_rotationSpeed * Time.deltaTime));

        }
    }

    
}