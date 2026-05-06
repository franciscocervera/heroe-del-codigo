using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections;

public class Dialogue : MonoBehaviour
{
    [Header("Referencia al jugador")]
    public Transform player;

    [Header("Control de diálogo")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;

    [Header("Indicador de interacción")]
    public GameObject interactionIcon;

    [Header("Líneas de diálogo")]
    [SerializeField, TextArea(4, 6)] private string[] dialogueLines;

    [Header("Opciones de diálogo")]
    [SerializeField] private float letraPorLetraVelocidad = 0.05f;

    [Header("Efecto de sonido por letra")]
    [SerializeField] private AudioClip letraSound;
    private AudioSource audioSource;

    [Header("Objeto que aparecerá al finalizar el diálogo")]
    [SerializeField] private GameObject jadePrefab;
    [SerializeField] private Transform puntoAparicion;

    private bool isPlayerInRange = false;
    private bool facingRight = true;
    private bool originalFacingRight = true;

    private int currentLineIndex = 0;
    private bool isDialogueActive = false;
    private Coroutine typingCoroutine;
    private bool isTyping = false;

    private bool jadeAparecido = false;

    void Start()
    {
        originalFacingRight = transform.localScale.x > 0;
        facingRight = originalFacingRight;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (interactionIcon != null)
            interactionIcon.SetActive(false);

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
    }

    void Update()
    {
        if (player != null && isPlayerInRange)
        {
            if (player.position.x > transform.position.x && !facingRight)
                Flip();
            else if (player.position.x < transform.position.x && facingRight)
                Flip();
        }

        if (Keyboard.current != null && Keyboard.current.leftCtrlKey.wasPressedThisFrame)
        {
            Interactuar();
        }

        if (!isPlayerInRange && isDialogueActive)
            EndDialogue();
    }

    public void Interactuar()
    {
        if (!isPlayerInRange)
            return;

        if (!isDialogueActive)
        {
            StartDialogue();
        }
        else
        {
            if (isTyping)
            {
                if (typingCoroutine != null)
                    StopCoroutine(typingCoroutine);

                dialogueText.text = dialogueLines[currentLineIndex];
                isTyping = false;
            }
            else
            {
                AdvanceDialogue();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = true;

            if (interactionIcon != null)
                interactionIcon.SetActive(true);

            FlipTowardPlayer();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = false;
            EndDialogue();

            if (interactionIcon != null)
                interactionIcon.SetActive(false);

            if (facingRight != originalFacingRight)
                Flip();
        }
    }

    private void Flip()
    {
        facingRight = !facingRight;

        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;

        if (interactionIcon != null)
        {
            Vector3 iconScale = interactionIcon.transform.localScale;
            iconScale.x *= -1;
            interactionIcon.transform.localScale = iconScale;
        }
    }

    private void FlipTowardPlayer()
    {
        if (player == null)
            return;

        if (player.position.x > transform.position.x && !facingRight)
            Flip();
        else if (player.position.x < transform.position.x && facingRight)
            Flip();
    }

    private void StartDialogue()
    {
        if (dialogueLines.Length == 0 || dialogueText == null || dialoguePanel == null)
            return;

        isDialogueActive = true;
        currentLineIndex = 0;
        dialoguePanel.SetActive(true);

        typingCoroutine = StartCoroutine(TypeLine(dialogueLines[currentLineIndex]));
    }

    private void AdvanceDialogue()
    {
        currentLineIndex++;

        if (currentLineIndex < dialogueLines.Length)
        {
            typingCoroutine = StartCoroutine(TypeLine(dialogueLines[currentLineIndex]));
        }
        else
        {
            EndDialogue();
            SpawnJade();
        }
    }

    private IEnumerator TypeLine(string line)
    {
        dialogueText.text = "";
        isTyping = true;

        foreach (char c in line)
        {
            dialogueText.text += c;

            if (letraSound != null && audioSource != null)
                audioSource.PlayOneShot(letraSound, 0.5f);

            yield return new WaitForSeconds(letraPorLetraVelocidad);
        }

        isTyping = false;
    }

    private void EndDialogue()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        isDialogueActive = false;
        isTyping = false;
        currentLineIndex = 0;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }

    private void SpawnJade()
    {
        if (jadeAparecido || jadePrefab == null)
            return;

        Vector3 posicion = puntoAparicion != null
            ? puntoAparicion.position
            : transform.position + new Vector3(1f, 0f, 0f);

        Instantiate(jadePrefab, posicion, Quaternion.identity);
        jadeAparecido = true;
    }
}