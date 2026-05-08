using UnityEngine;
using UnityEngine.AI;

public class NPCStateMachine : MonoBehaviour
{
    public enum NPCState
    {
        Idle,
        Patrol,
        Chase,
        Attack
    }

    public NPCState currentState;

    public Transform[] patrolPoints;
    public Transform player;

    public float detectionDistance = 10f;
    public float attackDistance = 1.5f;
    public float idleTime = 2f;
    public float attackCooldown = 1.5f;

    private NavMeshAgent agent;
    private Animator animator;

    private int currentPointIndex = 0;
    private float idleTimer = 0f;
    private float attackTimer = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();

        SetState(NPCState.Idle);
    }

    void Update()
    {
        attackTimer += Time.deltaTime;

        if (player != null)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, player.position);

            if (distanceToPlayer <= attackDistance)
            {
                SetState(NPCState.Attack);
            }
            else if (distanceToPlayer <= detectionDistance)
            {
                SetState(NPCState.Chase);
            }
            else if (currentState == NPCState.Chase || currentState == NPCState.Attack)
            {
                SetState(NPCState.Patrol);
            }
        }

        switch (currentState)
        {
            case NPCState.Idle:
                IdleState();
                break;

            case NPCState.Patrol:
                PatrolState();
                break;

            case NPCState.Chase:
                ChaseState();
                break;

            case NPCState.Attack:
                AttackState();
                break;
        }

        UpdateAnimation();
    }

    void SetState(NPCState newState)
    {
        if (currentState == newState)
            return;

        currentState = newState;

        if (newState == NPCState.Idle)
        {
            agent.isStopped = true;
            idleTimer = 0f;
        }

        if (newState == NPCState.Patrol)
        {
            agent.isStopped = false;

            if (patrolPoints.Length > 0)
            {
                agent.SetDestination(patrolPoints[currentPointIndex].position);
            }
        }

        if (newState == NPCState.Chase)
        {
            agent.isStopped = false;
        }

        if (newState == NPCState.Attack)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }
    }

    void IdleState()
    {
        idleTimer += Time.deltaTime;

        if (idleTimer >= idleTime)
        {
            SetState(NPCState.Patrol);
        }
    }

    void PatrolState()
    {
        if (patrolPoints.Length == 0)
            return;

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            currentPointIndex++;

            if (currentPointIndex >= patrolPoints.Length)
            {
                currentPointIndex = 0;
            }

            SetState(NPCState.Idle);
        }
    }

    void ChaseState()
    {
        if (player != null)
        {
            agent.SetDestination(player.position);
        }
    }

    void AttackState()
    {
        if (player == null)
            return;

        LookAtPlayer();

        if (attackTimer >= attackCooldown)
        {
            if (animator != null)
            {
                animator.SetTrigger("Attack");
            }

            attackTimer = 0f;
        }
    }

    void LookAtPlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 8f);
        }
    }

    void UpdateAnimation()
    {
        if (animator == null || agent == null)
            return;

        float speed = agent.velocity.magnitude;

        if (currentState == NPCState.Attack || agent.isStopped)
        {
            speed = 0f;
        }

        animator.SetFloat("Speed", speed);
    }
}