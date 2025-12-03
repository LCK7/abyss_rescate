using UnityEngine;

public class Collectible : MonoBehaviour
{
    // Cuando el jugador toca el objeto
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.CollectItem();
            Destroy(gameObject);
        }
    }
}
