using UnityEngine;

namespace Tanks.Complete
{
    public class SpeedBoost : MonoBehaviour
    {
        public float boostAmount = 10f;
        public float boostDuration = 5f;

        private void OnTriggerEnter(Collider other)
        {
            TankMovement movement = other.GetComponent<TankMovement>();
            if (movement != null)
            {
                movement.m_Speed += boostAmount;
                Invoke("DestroyBoost", 0f);
                Invoke("RestoreSpeed", boostDuration);
                gameObject.SetActive(false);
            }
        }

        private void RestoreSpeed()
        {
            TankMovement[] tanks = FindObjectsOfType<TankMovement>();
            foreach (var tank in tanks)
                tank.m_Speed -= boostAmount;
            Destroy(gameObject);
        }

        private void DestroyBoost() { }
    }
}
