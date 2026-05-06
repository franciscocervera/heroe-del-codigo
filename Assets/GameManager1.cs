using System.Collections;
using UnityEngine;
using System.Collections.Generic;


[RequireComponent(typeof(AudioSource))]

public class GameManager1 : MonoBehaviour
{
    [SerializeField] private AudioClip m_correctSound = null;
    [SerializeField] private AudioClip m_incorrectSound = null;
    [SerializeField] private Color m_correctColor = Color.black;
    [SerializeField] private Color m_incorrectColor = Color.black;
    [SerializeField] private float m_waitTime = 0.0f;

    private Quizz m_quizz = null;
    private QuizzUI m_quizzUI = null;
    private AudioSource m_audioSource = null;

    private void Start()
    {
        m_quizz = GameObject.FindObjectOfType<Quizz>();
        m_quizzUI = GameObject.FindObjectOfType<QuizzUI>();
        m_audioSource = GetComponent<AudioSource>();

        NextQuestion();
    }

    private void NextQuestion()
    {
        m_quizzUI.Construtc(m_quizz.GetRandom(), GiveAnswer);
    }

    private void GiveAnswer(OptionButton optionButton)
    {
        StartCoroutine(GiveAnswerRoutine(optionButton));
    }

    private IEnumerator GiveAnswerRoutine(OptionButton optionButton)
    {
        if (m_audioSource.isPlaying)
            m_audioSource.Stop();

        m_audioSource.clip = optionButton.Option.correct ? m_correctSound : m_incorrectSound;
        optionButton.SetColor(optionButton.Option.correct ? m_correctColor : m_incorrectColor);

        m_audioSource.Play();

        yield return new WaitForSeconds(m_waitTime);

        NextQuestion();




    }

}