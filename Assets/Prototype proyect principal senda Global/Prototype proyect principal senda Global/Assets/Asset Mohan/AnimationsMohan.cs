using Unity.AI.Assistant.Agents;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class AnimationsMohan : MonoBehaviour
{
    private NavMeshAgent agent;
    public Animator animator;

    [Header("Settings Velocity ")]
    public float umbralRun = 2.5f;

    private static readonly int running = Animator.StringToHash("Running");
    private static readonly int speed = Animator.StringToHash("Speed");
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        if (animator == null) animator = GetComponentInChildren<Animator>();

        if (animator != null) animator.applyRootMotion = false;
    }

    // Update is called once per frame
    private void Update()
    {
        if (agent == null || animator == null) return;

        float velocidad = agent.velocity.magnitude;

        animator.SetFloat(speed, velocidad);
        animator.SetBool(running, velocidad >= umbralRun);
    }
}
