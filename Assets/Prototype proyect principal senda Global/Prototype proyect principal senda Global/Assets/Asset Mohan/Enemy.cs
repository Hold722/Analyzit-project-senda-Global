using UnityEngine;
using UnityEngine.AI;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Referencias")]
    public Transform player;                 // Si está vacío busca el tag "Player"
    public NavMeshAgent navMeshAgent;
    public MohanAdvertencia advertencia;     // Arrastra aquí el componente MohanAdvertencia

    [Header("Patrullaje")]
    public Transform[] patrolPoints;
    public float patrolSpeed = 2f;
    public float waitAtPoint = 1f;

    [Header("Visión")]
    public float visionRadius = 12f;
    [Range(0, 360)] public float visionAngle = 120f;
    public float closeDetectionRadius = 4f;   // Te siente aunque estés de lado o atrás
    public float eyeHeight = 1.5f;
    public LayerMask obstacleMask = ~0;

    [Header("Persecución")]
    public float chaseSpeed = 4.5f;
    public float loseSightTime = 2f;

    private int currentPointIndex;
    private float waitTimer;
    private float loseTimer;
    private bool chasing;

    private void Awake()
    {
        if (navMeshAgent == null) navMeshAgent = GetComponent<NavMeshAgent>();

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        Animator anim = GetComponentInChildren<Animator>();
        if (anim != null) anim.applyRootMotion = false;
    }

    private void Start()
    {
        if (navMeshAgent == null)
        {
            Debug.LogError("EnemyPatrol: falta el NavMeshAgent en Mohan.", this);
            enabled = false;
            return;
        }

        if (player == null)
            Debug.LogWarning("EnemyPatrol: no hay jugador (revisa el tag Player).", this);

        if (patrolPoints == null || patrolPoints.Length == 0)
            Debug.LogWarning("EnemyPatrol: no hay Patrol Points.", this);

        if (!navMeshAgent.isOnNavMesh)
        {
            if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 5f, NavMesh.AllAreas))
                navMeshAgent.Warp(hit.position);
            else
            {
                Debug.LogError("EnemyPatrol: Mohan no está sobre el NavMesh. Haz Bake.", this);
                enabled = false;
                return;
            }
        }

        navMeshAgent.speed = patrolSpeed;
        GoToCurrentPoint();
    }

    private void Update()
    {
        if (player == null) return;

        bool sees = CanSeePlayer();

        if (sees)
        {
            if (!chasing)
            {
                chasing = true;
                Debug.Log("Mohan te detectó");
                if (advertencia != null) advertencia.MostrarAdvertencia();
            }
            loseTimer = loseSightTime;
        }
        else if (chasing)
        {
            loseTimer -= Time.deltaTime;
            if (loseTimer <= 0f)
            {
                chasing = false;
                if (advertencia != null) advertencia.OcultarAdvertencia();
                navMeshAgent.speed = patrolSpeed;
                GoToCurrentPoint();
            }
        }

        if (chasing)
        {
            navMeshAgent.isStopped = false;
            navMeshAgent.speed = chaseSpeed;
            navMeshAgent.SetDestination(player.position);
        }
        else
        {
            Patrol();
        }
    }

    private void Patrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;
        if (navMeshAgent.pathPending) return;

        if (navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance + 0.5f)
        {
            waitTimer += Time.deltaTime;
            if (waitTimer >= waitAtPoint)
            {
                waitTimer = 0f;
                currentPointIndex = (currentPointIndex + 1) % patrolPoints.Length;
                GoToCurrentPoint();
            }
        }
    }

    private void GoToCurrentPoint()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;
        if (patrolPoints[currentPointIndex] == null) return;

        navMeshAgent.isStopped = false;
        navMeshAgent.SetDestination(patrolPoints[currentPointIndex].position);
    }

    private bool CanSeePlayer()
    {
        Vector3 delta = player.position - transform.position;
        delta.y = 0f;
        float dist = delta.magnitude;

        if (dist > visionRadius) return false;

        bool cerca = dist <= closeDetectionRadius;
        bool enCono = Vector3.Angle(transform.forward, delta) <= visionAngle * 0.5f;

        if (!cerca && !enCono) return false;

        return HayLineaDeVision();
    }

    private bool HayLineaDeVision()
    {
        Vector3 ojos = transform.position + Vector3.up * eyeHeight;
        Vector3 objetivo = player.position + Vector3.up * 1f;
        Vector3 dir = objetivo - ojos;

        RaycastHit[] golpes = Physics.RaycastAll(ojos, dir.normalized, dir.magnitude,
                                                 obstacleMask, QueryTriggerInteraction.Ignore);

        float mejor = float.MaxValue;
        bool ve = true;

        foreach (RaycastHit h in golpes)
        {
            if (h.transform.IsChildOf(transform)) continue;

            if (h.distance < mejor)
            {
                mejor = h.distance;
                ve = h.transform == player || h.transform.IsChildOf(player);
            }
        }
        return ve;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, visionRadius);
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, closeDetectionRadius);

        Vector3 izq = Quaternion.Euler(0, -visionAngle / 2f, 0) * transform.forward * visionRadius;
        Vector3 der = Quaternion.Euler(0, visionAngle / 2f, 0) * transform.forward * visionRadius;
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + izq);
        Gizmos.DrawLine(transform.position, transform.position + der);

        if (patrolPoints != null)
        {
            Gizmos.color = Color.cyan;
            foreach (Transform p in patrolPoints)
                if (p != null) Gizmos.DrawSphere(p.position, 0.3f);
        }
    }
}