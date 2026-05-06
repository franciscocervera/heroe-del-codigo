using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // Necesario para mostrar texto en pantalla (si usas Text)
using TMPro;         // Opcional: si usas TextMeshProUGUI

[RequireComponent(typeof(AudioSource))]
public class QuizzGamer : MonoBehaviour
{
    [Header("Sonidos y Colores")]
    [SerializeField] private AudioClip m_correctSound = null;
    [SerializeField] private AudioClip m_incorrectSound = null;
    [SerializeField] private Color m_correctColor = Color.black;
    [SerializeField] private Color m_incorrectColor = Color.black;
    [SerializeField] private float m_waitTime = 0.5f;

    [Header("Configuración del Quiz")]
    [SerializeField] private int m_totalCorrectToWin = 3;

    [Header("UI del Mensaje de Victoria")]
    [SerializeField] private GameObject winMessagePanel; // Panel o texto que dice "¡Has ganado!"
    [SerializeField] private TextMeshProUGUI winMessageTMP; // Si usas TextMeshPro
    [SerializeField] private Text winMessageText; // Si usas el Text clásico

    private Quizz m_quizz = null;
    private QuizzUI m_quizzUI = null;
    private AudioSource m_audioSource = null;

    private int m_correctAnswersCount = 0;

    private void Start()
    {
        m_quizz = GameObject.FindObjectOfType<Quizz>();
        m_quizzUI = GameObject.FindObjectOfType<QuizzUI>();
        m_audioSource = GetComponent<AudioSource>();



        // Ocultar el mensaje al inicio
        if (winMessagePanel != null)
            winMessagePanel.SetActive(false);

        NextQuestion();
    }

    private void NextQuestion()
    {
        if (m_correctAnswersCount < m_totalCorrectToWin)
        {
            m_quizzUI.Construtc(m_quizz.GetRandom(), GiveAnswer);
        }
        else
        {
            HideQuizUI();
            ShowWinMessage();
        }
    }

    private void GiveAnswer(OptionButton optionButton)
    {
        StartCoroutine(GiveAnswerRoutine(optionButton));
    }

    private IEnumerator GiveAnswerRoutine(OptionButton optionButton)
    {
        if (m_audioSource.isPlaying)
            m_audioSource.Stop();

        bool isCorrect = optionButton.Option.correct;
        m_audioSource.clip = isCorrect ? m_correctSound : m_incorrectSound;
        optionButton.SetColor(isCorrect ? m_correctColor : m_incorrectColor);

        m_audioSource.Play();

        yield return new WaitForSeconds(m_waitTime);

        if (isCorrect)
        {
            m_correctAnswersCount++;

            if (m_correctAnswersCount < m_totalCorrectToWin)
            {
                NextQuestion();
            }
            else
            {
                HideQuizUI();
                ShowWinMessage();
            }
        }
        else
        {
            GameOver();
        }
    }

    private void HideQuizUI()
    {
        if (m_quizzUI != null)
            m_quizzUI.gameObject.SetActive(false);
    }

    private void ShowWinMessage()
    {
        if (winMessagePanel != null)
            winMessagePanel.SetActive(true);

        if (winMessageTMP != null)
            winMessageTMP.text = "🎉 ¡Has ganado! 🎉";

        if (winMessageText != null)
            winMessageText.text = "🎉 ¡Has ganado! 🎉";

        Debug.Log("🎉 ¡Has ganado! El quiz ha terminado y solo se muestra el personaje.");
    }

    private void GameOver()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex - 1);
    }
}

