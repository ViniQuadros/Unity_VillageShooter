using UnityEngine;

public class AmmoPickUp : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerShooting playerShooting = collision.GetComponent<PlayerShooting>();
            if (playerShooting != null)
            {
                int ammoAmount = Random.Range(5, 15);
                playerShooting.AddAmmo(ammoAmount);
                Destroy(gameObject);
            }
        }
    }
}
