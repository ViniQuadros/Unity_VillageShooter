using UnityEngine;

public class HealthPickUp : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                int healthAmount = Random.Range(10, 30);
                playerHealth.Heal(healthAmount);
                Destroy(gameObject);
            }
        }
    }
}
