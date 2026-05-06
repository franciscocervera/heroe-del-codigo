using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitToPrevious : MonoBehaviour
{
    [Header("Nombre exacto de la escena anterior (como aparece en Build Settings)")]
    public string previousSceneName;

    private bool hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered) return;
        if (!other.CompareTag("Player")) return;

        hasTriggered = true;

        Debug.Log("Intentando cargar la escena anterior...");

        if (!string.IsNullOrEmpty(previousSceneName))
        {
            Debug.Log("Cargando escena anterior: " + previousSceneName);
            SceneManager.LoadScene(previousSceneName);
        }
        else
        {
            int currentIndex = SceneManager.GetActiveScene().buildIndex;
            int previousIndex = currentIndex - 1;

            if (previousIndex >= 0)
            {
                Debug.Log("Cargando escena anterior por índice: " + previousIndex);
                SceneManager.LoadScene(previousIndex);
            }
            else
            {
                Debug.LogWarning("Ya estás en la primera escena, no hay anterior.");
            }
        }
    }
}

