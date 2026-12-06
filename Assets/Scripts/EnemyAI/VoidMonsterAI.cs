using System.Collections.Generic;
//using System.Threading.Tasks.Dataflow;
using UnityEngine;

public class VoidMonsterAI : MonoBehaviour
{
    // references for A* and the patrol locations
    public AStarPathfinding pathfinding;
    public Transform[] patrolPoints;

    // movement settings
    public float moveSpeed = 2f;
    public float waypointRadius = 0.2f;
    public float timeToTarget = 0.25f;
    public float turnSpeed = 180f;
    private Transform destination;
    private int patrolCount;

    // stores the current A* path
    private List<Vector3> path = new List<Vector3>();
    private int currentWaypoint;

    void Start()
    {
        ChooseNewPatrolPoint();
    }

    void Update()
    {
        FollowPath();
    }

    void ChooseNewPatrolPoint()
    {
        // stops if the pathfinding or patrol points are missing
        if (pathfinding == null ||
            patrolPoints == null ||
            patrolPoints.Length == 0)
        {
            return;
        }

        // selects the next patrol point
        /*
        if(IndexOf<Transform>(patrolPoints, destination) == patrolPoints.Length - 1)
        {
            destination = patrolPoints[0];
        }
        else{
            destination =
                patrolPoints[destination + 1];//Random.Range(0, patrolPoints.Length)];
        }*/
        if(patrolCount >= patrolPoints.Length)
        {
            patrolCount = 0;
        }
        Transform destination =
            patrolPoints[patrolCount];

        // calculates an A* path to the selected point
        path = pathfinding.FindPath(
            transform.position,
            destination.position
        );

        currentWaypoint = 0;
    }

    void FollowPath()
    {
        // chooses another destination when the path is finished
        if (path == null || currentWaypoint >= path.Count)
        {
            patrolCount += 1;
            ChooseNewPatrolPoint();
            return;
        }

        if (MoveTowards(path[currentWaypoint]))
        {
            currentWaypoint++;
        }
    }

    bool MoveTowards(Vector3 target)
    {
        // keeps the monster at the same height
        target.y = transform.position.y;

        Vector3 direction = target - transform.position;
        float distance = direction.magnitude;

        if (distance <= waypointRadius){
            return true;
        }

        // uses Kinematic Arrive to approach each A* point
        float speed = Mathf.Min(
            distance / timeToTarget,
            moveSpeed
        );

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            turnSpeed * Time.deltaTime
        );

        float step = Mathf.Min(
            speed * Time.deltaTime,
            distance
        );

        transform.position += direction.normalized * step;

        return false;
    }

    void OnDrawGizmosSelected()
    {
        if (path == null)
            return;

        // displays the A* route in the Scene view
        Gizmos.color = Color.magenta;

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