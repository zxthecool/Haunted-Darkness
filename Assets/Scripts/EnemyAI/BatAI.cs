using System.Collections.Generic;
using UnityEngine;

public class BatAI : MonoBehaviour
{

    // references needed for the bat to find paths and detect the player
    public AStarPathfinding pathfinding;
    public Transform player;
    public Transform[] patrolPoints;

    // bat movement settings
    public float detectionRange = 8f;
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;
    public float waypointRadius = 0.2f;
    public float timeToTarget = 0.25f;
    public float turnSpeed = 360f;

    // stores the current A* path
    private List<Vector3> path = new List<Vector3>();
    private int currentWaypoint;
    private bool wasChasing;


    // starts the bat at a random patrol point
    void Start()
    {
        ChooseNewPatrolPoint();
    }

    void Update()
    {
        // stops the code if the player was not assigned
        if (player == null)
            return;

        float playerDistance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (playerDistance <= detectionRange && CanSeePlayer())
        {
            wasChasing = true;
            MoveTowards(player.position, chaseSpeed);
        }
        else
        {
            if (wasChasing)
            {
                wasChasing = false;
                ChooseNewPatrolPoint();
            }

            FollowPatrolPath();
        }
    }

    void ChooseNewPatrolPoint()
    {
        // makes sure everything needed is assigned
        if (pathfinding == null ||
            patrolPoints == null ||
            patrolPoints.Length == 0)
        {
            return;
        }

        Transform destination =
            patrolPoints[Random.Range(0, patrolPoints.Length)];

        // uses A* to create a path to the patrol point
        path = pathfinding.FindPath(
            transform.position,
            destination.position
        );

        currentWaypoint = 0;
    }

    void FollowPatrolPath()
    {
        // chooses a new location when the path is finished
        if (path == null || currentWaypoint >= path.Count)
        {
            ChooseNewPatrolPoint();
            return;
        }
        // moves toward the current point in the path
        if (MoveTowards(path[currentWaypoint], patrolSpeed))
        {
            currentWaypoint++;
        }
    }

    bool MoveTowards(Vector3 target, float maxSpeed)
    {
        // keeps the bat at the same height
        target.y = transform.position.y;

        Vector3 direction = target - transform.position;
        float distance = direction.magnitude;


        // tells the bat when it reached the point
        if (distance <= waypointRadius)
            return true;
        
        // slows down as the bat gets closer to the target
        float speed = Mathf.Min(
            distance / timeToTarget,
            maxSpeed
        );

         // turns the bat toward its target
        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            turnSpeed * Time.deltaTime
        );

        //moves the bat forward
        float step = Mathf.Min(
            speed * Time.deltaTime,
            distance
        );

        transform.position +=
            direction.normalized * step;

        return false;
    }

    bool CanSeePlayer()
    {
        // checks if the bat can see the player without a wall between them
        Vector3 batPosition =
            transform.position + Vector3.up * 0.5f;

        Vector3 playerPosition =
            player.position + Vector3.up * 0.5f;

        if (Physics.Linecast(
                batPosition,
                playerPosition,
                out RaycastHit hit))
        {
            return hit.transform == player ||
                hit.transform.IsChildOf(player);
        }

        return true;
    }



    void OnDrawGizmosSelected()
    {
        // shows the bat's detection range in the Scene view
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(
            transform.position,
            detectionRange
        );

        if (path == null)
            return;


        // shows the A* path using green dots and lines
        Gizmos.color = Color.green;

        for (int i = currentWaypoint; i < path.Count; i++)
        {
            Gizmos.DrawSphere(path[i], 0.1f);

            if (i > currentWaypoint)
            {
                Gizmos.DrawLine(path[i - 1], path[i]);
            }
        }
    }
}