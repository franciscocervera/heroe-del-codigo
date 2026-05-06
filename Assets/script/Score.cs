using UnityEngine;
using UnityEngine.UI; // Necesario para usar UI Text
using TMPro; // Si usas TextMeshPro

public class Score : MonoBehaviour
{
    public int totalScore = 0;
    public TextMeshProUGUI scoreText; // Asigna en el Inspector (TextMeshPro)
    // Si usas Text normal: usa `public Text scoreText;`

    private void Start()
    {
        UpdateScoreUI();
    }

    public void AddScore(int value)
    {
        totalScore += value;
        UpdateScoreUI();
        Debug.Log("Puntaje actual: " + totalScore);
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Jades: " + totalScore;
        }
    }
}
