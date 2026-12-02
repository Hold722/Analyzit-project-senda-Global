using UnityEngine;

public class ElianaNPC : MonoBehaviour
{
    [Header("Referencias")]
    public Transform jugador;               // Si está vacío busca el tag "Player"
    public Animator animator;               // Si está vacío lo busca solo

    [Header("Interacción")]
    public float distanciaActivacion = 4f;  // A esta distancia empieza a hablar
    public float distanciaSalida = 5f;      // A esta distancia deja de hablar (un poco mayor evita parpadeos)

    [Header("Mirar al jugador")]
    public bool mirarAlJugador = true;
    public float velocidadGiro = 5f;

    private static readonly int Hablando = Animator.StringToHash("Hablando");
    private bool estaHablando;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (jugador == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) jugador = p.transform;
        }
    }

    private void Update()
    {
        if (jugador == null || animator == null) return;

        Vector3 delta = jugador.position - transform.position;
        delta.y = 0f;
        float distancia = delta.magnitude;

        if (!estaHablando && distancia <= distanciaActivacion)
            estaHablando = true;
        else if (estaHablando && distancia > distanciaSalida)
            estaHablando = false;

        animator.SetBool(Hablando, estaHablando);

        // Gira suavemente hacia el jugador mientras habla
        if (estaHablando && mirarAlJugador && delta.sqrMagnitude > 0.01f)
        {
            Quaternion rot = Quaternion.LookRotation(delta.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, rot, velocidadGiro * Time.deltaTime);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, distanciaActivacion);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, distanciaSalida);
    }
}