using UnityEngine;

public class JadePickup : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("El jugador tomó el jade!");
            Destroy(gameObject); // El jade desaparece
        }
    }
}
