using UnityEngine;

namespace Tanks.Complete
{
    public class ShieldPickup : MonoBehaviour
    {
        public float shieldDuration = 5f;

        private void OnTriggerEnter(Collider other)
        {
            TankHealth health = other.GetComponent<TankHealth>();
            if (health != null)
            {
                health.m_IsShielded = true;
                gameObject.SetActive(false);
                Invoke("RemoveShield", shieldDuration);
            }
        }

        private void RemoveShield()
        {
            TankHealth[] tanks = FindObjectsOfType<TankHealth>();
            foreach (var tank in tanks)
                tank.m_IsShielded = false;
            Destroy(gameObject);
        }
    }
}
