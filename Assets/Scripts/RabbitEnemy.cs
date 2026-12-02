using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class RabbitEnemy : MonoBehaviour
{
    public Transform targetPlayer;
    public float chaseRange = 5000f;

    private NavMeshAgent agent;
    private Animator animator;
    private float pathUpdateTimer = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>(); // Finds Animator on the child RabbitEnemy
    }

    void Update()
    {
        if (targetPlayer == null || !agent.isOnNavMesh) return;

        pathUpdateTimer -= Time.deltaTime;
        if (pathUpdateTimer <= 0f)
        {
            pathUpdateTimer = 0.25f;
            float distance = Vector3.Distance(transform.position, targetPlayer.position);

            if (distance <= chaseRange)
            {
                agent.SetDestination(targetPlayer.position);
            }
        }

        if (animator != null)
        {
            animator.SetFloat("Speed", agent.velocity.magnitude);
        }
    }
}