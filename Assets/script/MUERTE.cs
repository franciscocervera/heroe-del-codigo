using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para recargar escenas

public class MUERTE : MonoBehaviour
{
    [Header("Etiqueta del jugador")]
    public string playerTag = "Player"; // Asegúrate de que tu jugador tenga esta etiqueta

    // Si usas collider con "Is Trigger" activado
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            ReiniciarEscena();
        }
    }

    // Si usas collider sin "Is Trigger"
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag(playerTag))
        {
            ReiniciarEscena();
        }
    }

    private void ReiniciarEscena()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
