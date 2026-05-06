using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitE2toE3 : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            int currentIndex = SceneManager.GetActiveScene().buildIndex;
            Debug.Log("Cargando siguiente escena con índice: " + (currentIndex + 1));
            SceneManager.LoadScene(currentIndex + 1);
        }
    }
}
