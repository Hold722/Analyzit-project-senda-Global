using UnityEngine;
using UnityEngine.AI;

public class PatasolaPatrol : MonoBehaviour
{
    [Header("Movement & Vision")]
    public float speed = 15f;
    public Transform player; // Arrastra aquí el jugador en el Inspector
    public float visionRadius = 35f;

    [Header("Warning UI & Audio")]
    public GameObject AdvertenciaImagen;
    public AudioSource AudioAdvertencia;
    private bool advertenciaActiva = false;

    [Header("Patrol Route")]
    public Transform[] patrolPoints;
    private int currentPointIndex = 0;

    [Header("Idle Wait Settings")]
    public float waitTime = 3f;
    private float waitTimer;
    private bool isWaiting = true;

    private NavMeshAgent agent;
    private Animator anim;

    void Awake()
    {
        if (AudioAdvertencia == null)
        {
            AudioAdvertencia = GetComponentInChildren<AudioSource>();
        }

        if (AudioAdvertencia == null)
        {
            Debug.LogWarning("PatasolaPatrol: no encontré ningún AudioSource. Arrástralo al campo Audio Advertencia.", this);
        }
    }

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();

        if (AdvertenciaImagen != null)
        {
            AdvertenciaImagen.SetActive(false);
        }

        if (agent != null)
        {
            agent.speed = speed;
        }

        MoveToNextPoint();
    }

    void Update()
    {
        if (agent == null) return;

        // 1. Velocidad para el Animator
        if (anim != null)
        {
            float currentSpeed = agent.velocity.magnitude;
            anim.SetFloat("Speed", currentSpeed);
        }

        // 2. Si no hay jugador asignado, solo patrulla
        if (player == null)
        {
            OcultarAdvertencia();
            HandlePatrol();
            return;
        }

        // 3. Distancia real al jugador
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // 4. Rango de visión: Chase + Advertencia
        if (distanceToPlayer <= visionRadius)
        {
            isWaiting = false;
            agent.SetDestination(player.position);
            MostrarAdvertencia();
        }
        else
        {
            OcultarAdvertencia();
            HandlePatrol();
        }
    }

    void HandlePatrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance && !isWaiting)
        {
            isWaiting = true;
            waitTimer = waitTime;
        }

        if (isWaiting)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                isWaiting = false;
                MoveToNextPoint();
            }
        }
    }

    void MoveToNextPoint()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;

        agent.SetDestination(patrolPoints[currentPointIndex].position);
        currentPointIndex = (currentPointIndex + 1) % patrolPoints.Length;
    }

    public void MostrarAdvertencia()
    {
        if (AdvertenciaImagen != null && !AdvertenciaImagen.activeSelf)
        {
            AdvertenciaImagen.SetActive(true);
        }

        if (!advertenciaActiva)
        {
            advertenciaActiva = true;

            if (AudioAdvertencia != null && AudioAdvertencia.clip != null)
            {
                AudioAdvertencia.PlayOneShot(AudioAdvertencia.clip);
            }
            else if (AudioAdvertencia != null)
            {
                AudioAdvertencia.Play();
            }
        }
    }

    public void OcultarAdvertencia()
    {
        if (AdvertenciaImagen != null && AdvertenciaImagen.activeSelf)
        {
            AdvertenciaImagen.SetActive(false);
        }

        advertenciaActiva = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Matrix4x4 oldMatrix = Gizmos.matrix;
        Gizmos.matrix = Matrix4x4.TRS(transform.position, Quaternion.identity, Vector3.one);
        Gizmos.DrawWireSphere(Vector3.zero, visionRadius);
        Gizmos.matrix = oldMatrix;
    }
}