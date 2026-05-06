using UnityEngine;
using UnityEngine.InputSystem;

public class Jugador : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 5f;

    [Header("Salto")]
    public float fuerzaSalto = 5f;
    public int maxSaltos = 2;
    private int saltosRestantes;

    [Header("Audio")]
    public AudioSource pasosAudio;
    public AudioSource saltoAudio;

    [Header("Reinicio")]
    public float limiteCaida = -10f;
    private Vector3 posicionInicial;

    private Rigidbody2D rb;
    private Animator animator;

    private float movimientoTeclado = 0f;
    private float movimientoUI = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        saltosRestantes = maxSaltos;
        posicionInicial = transform.position;

        rb.freezeRotation = true;

        if (pasosAudio == null || saltoAudio == null)
        {
            AudioSource[] audios = GetComponents<AudioSource>();

            if (audios.Length > 0)
                pasosAudio = audios[0];

            if (audios.Length > 1)
                saltoAudio = audios[1];
        }
    }

    void Update()
    {
        if (transform.position.y < limiteCaida)
        {
            ReiniciarPosicion();
            return;
        }

        LeerTeclado();

        float movimientoFinal = movimientoUI != 0f ? movimientoUI : movimientoTeclado;

        rb.linearVelocity = new Vector2(movimientoFinal * velocidad, rb.linearVelocity.y);

        if (animator != null)
            animator.SetBool("correr", movimientoFinal != 0);

        ControlarSonidoPasos(movimientoFinal);

        if (movimientoFinal != 0)
        {
            Vector3 escala = transform.localScale;
            escala.x = Mathf.Abs(escala.x) * Mathf.Sign(movimientoFinal);
            transform.localScale = escala;
        }

        transform.rotation = Quaternion.identity;
    }

    private void LeerTeclado()
    {
        movimientoTeclado = 0f;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.aKey.isPressed)
            movimientoTeclado = -1f;
        else if (Keyboard.current.dKey.isPressed)
            movimientoTeclado = 1f;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
            IntentarSaltar();
    }

    public void PressLeft()
    {
        movimientoUI = -1f;
    }

    public void ReleaseLeft()
    {
        if (movimientoUI < 0f)
            movimientoUI = 0f;
    }

    public void PressRight()
    {
        movimientoUI = 1f;
    }

    public void ReleaseRight()
    {
        if (movimientoUI > 0f)
            movimientoUI = 0f;
    }

    public void PressJump()
    {
        IntentarSaltar();
    }

    private void IntentarSaltar()
    {
        if (saltosRestantes > 0)
            Saltar();
    }

    void Saltar()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
        rb.AddForce(new Vector2(0, fuerzaSalto), ForceMode2D.Impulse);

        saltosRestantes--;

        if (animator != null)
            animator.SetBool("salto", true);

        if (pasosAudio != null && pasosAudio.isPlaying)
            pasosAudio.Stop();

        if (saltoAudio != null)
            saltoAudio.Play();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Suelo"))
        {
            saltosRestantes = maxSaltos;

            if (animator != null)
                animator.SetBool("salto", false);
        }
    }

    private void ControlarSonidoPasos(float movimiento)
    {
        if (pasosAudio == null) return;

        bool enSuelo = saltosRestantes == maxSaltos;

        if (movimiento != 0 && enSuelo)
        {
            if (!pasosAudio.isPlaying)
                pasosAudio.Play();
        }
        else
        {
            if (pasosAudio.isPlaying)
                pasosAudio.Stop();
        }
    }

    private void ReiniciarPosicion()
    {
        transform.position = posicionInicial;
        rb.linearVelocity = Vector2.zero;
        saltosRestantes = maxSaltos;
        movimientoUI = 0f;
        movimientoTeclado = 0f;

        if (animator != null)
            animator.SetBool("salto", false);

        if (pasosAudio != null && pasosAudio.isPlaying)
            pasosAudio.Stop();

        Debug.Log("Jugador reiniciado a su posición inicial.");
    }
}