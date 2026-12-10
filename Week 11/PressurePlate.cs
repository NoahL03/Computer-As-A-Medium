using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    public GameObject spikes;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            spikes.SetActive(true);
        }
    }
}