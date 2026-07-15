using UnityEngine;
using UnityEngine.AI;

// Attach this to your NPC (which should already have a NavMeshAgent component
// since your NavMesh is baked). This gives the NPC a simple 3-state FSM:
// Patrol -> Alert (reacts to player proximity) -> Chase.
// Drag empty GameObjects placed around your scene into patrolPoints for the walking path.
[RequireComponent(typeof(NavMeshAgent))]
public class NPCBehavior : MonoBehaviour
{
    private enum State { Patrol, Alert, Chase }
    private State currentState = State.Patrol;

    [Header("Patrol Settings")]
    public Transform[] patrolPoints;
    public float patrolSpeed = 1.5f;
    [Tooltip("How close the NPC needs to get to a patrol point before moving to the next")]
    public float waypointTolerance = 0.5f;
    [Tooltip("Seconds to wait at each patrol point")]
    public float waitTimeAtPoint = 2f;

    [Header("Player Detection")]
    public Transform player;
    [Tooltip("Distance at which the NPC notices the player and goes alert (stops, looks around)")]
    public float alertRadius = 8f;
    [Tooltip("Distance at which the NPC starts actively chasing/approaching the player")]
    public float chaseRadius = 4f;
    public float chaseSpeed = 3.5f;

    [Header("Alert Behavior")]
    [Tooltip("Seconds the NPC pauses/looks around when it first notices the player before deciding to chase")]
    public float alertReactionTime = 1f;

    private NavMeshAgent agent;
    private int currentPatrolIndex = 0;
    private float waitTimer = 0f;
    private float alertTimer = 0f;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = patrolSpeed;

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }
    }

    void Start()
    {
        if (patrolPoints.Length > 0)
        {
            agent.SetDestination(patrolPoints[currentPatrolIndex].position);
        }
    }

    void Update()
    {
        if (player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        switch (currentState)
        {
            case State.Patrol:
                HandlePatrol(distanceToPlayer);
                break;
            case State.Alert:
                HandleAlert(distanceToPlayer);
                break;
            case State.Chase:
                HandleChase(distanceToPlayer);
                break;
        }
    }

    private void HandlePatrol(float distanceToPlayer)
    {
        if (patrolPoints.Length == 0) return;

        // Check if player has entered alert range
        if (distanceToPlayer <= alertRadius)
        {
            EnterAlertState();
            return;
        }

        // Standard patrol loop
        if (!agent.pathPending && agent.remainingDistance <= waypointTolerance)
        {
            waitTimer += Time.deltaTime;
            if (waitTimer >= waitTimeAtPoint)
            {
                waitTimer = 0f;
                currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
                agent.SetDestination(patrolPoints[currentPatrolIndex].position);
            }
        }
    }

    private void EnterAlertState()
    {
        currentState = State.Alert;
        alertTimer = 0f;
        agent.isStopped = true;
    }

    private void HandleAlert(float distanceToPlayer)
    {
        // Player left the area before we finished reacting, go back to patrol
        if (distanceToPlayer > alertRadius)
        {
            agent.isStopped = false;
            currentState = State.Patrol;
            return;
        }

        // Face the player while "noticing" them
        Vector3 lookDir = (player.position - transform.position);
        lookDir.y = 0f;
        if (lookDir.sqrMagnitude > 0.01f)
        {
            Quaternion lookRot = Quaternion.LookRotation(lookDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, Time.deltaTime * 5f);
        }

        alertTimer += Time.deltaTime;
        if (alertTimer >= alertReactionTime)
        {
            agent.isStopped = false;
            agent.speed = chaseSpeed;
            currentState = State.Chase;
        }
    }

    private void HandleChase(float distanceToPlayer)
    {
        // Player got away, go back to patrolling
        if (distanceToPlayer > alertRadius * 1.5f)
        {
            agent.speed = patrolSpeed;
            currentState = State.Patrol;
            if (patrolPoints.Length > 0)
                agent.SetDestination(patrolPoints[currentPatrolIndex].position);
            return;
        }

        agent.SetDestination(player.position);

        // Optional: once within chaseRadius, you could trigger an attack/interaction here
        if (distanceToPlayer <= chaseRadius)
        {
            // Hook your attack, dialogue trigger, or capture logic here
        }
    }

    // Visualize detection radii in the editor
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, alertRadius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, chaseRadius);
    }
}
