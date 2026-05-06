using UnityEngine;

public class TriggerDebug : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("🎯 Trigger detectado con: " + other.name);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("💥 Colisión detectada con: " + collision.collider.name);
    }
}
