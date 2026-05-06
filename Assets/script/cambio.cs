using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Exit : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        // Verifica que el objeto que entra al trigger sea el jugador
        if (other.CompareTag("Player"))
        {
            // Obtiene el índice de la escena actual
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

            // Calcula el índice de la escena anterior
            int previousSceneIndex = currentSceneIndex - 1;

            // Verifica que exista una escena anterior antes de cargarla
            if (previousSceneIndex >= 0)
            {
                SceneManager.LoadScene(previousSceneIndex);
            }
            else
            {
                Debug.LogWarning("No hay una escena anterior en el Build Settings.");
            }
        }
    }
}
