using UnityEngine;

public class CAIDA : MonoBehaviour
{
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Evita que caiga antes de tiempo
        if (rb != null)
        {
            rb.useGravity = false;
            rb.isKinematic = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Cuando el jugador lo toca, activa la caída
        if (other.CompareTag("Player"))
        {
            rb.useGravity = true;
            rb.isKinematic = false;
        }
    }
}
