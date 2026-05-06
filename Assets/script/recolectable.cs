using UnityEngine;

public class Recolectable : MonoBehaviour
{
    public int valorJade = 1; // Valor que suma al puntaje

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Buscar el componente Score en la escena
            Score ScoreManager = FindObjectOfType<Score>();
            if (ScoreManager != null)
            {
                ScoreManager.AddScore(valorJade);
            }

            Destroy(other.gameObject); // Destruye el jade (no el jugador)
        }
    }
}

