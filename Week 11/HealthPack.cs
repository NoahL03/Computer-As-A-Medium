using UnityEngine;

public class HealthPack : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth player = other.GetComponent<PlayerHealth>();

            if (player.health < 100)
            {
                player.health = Mathf.Min(player.health + 10, 100);
            }

            Destroy(gameObject);
        }
    }
}