using UnityEngine;
using System.Collections.Generic;

public class KinematicArrive : MonoBehaviour
{
    public AStarPathfinding pathfinding;
    public Transform target;

    public float maxSpeed = 3f;
    public float radius = 0.05f;
    public float timeToTarget = 0.25f;
    public float turnSpeed = 360f;

    private List<Vector3> path = new List<Vector3>();
    private int currentWaypoint = 0;


    void Start()
    {
        if (pathfinding != null && target != null)
        {
            path = pathfinding.FindPath(
            transform.position,
            target.position
            );

        currentWaypoint = 0;
        }
    }


    void Update()
    {
        // Stops if there are no remaining points
        if (currentWaypoint >= path.Count)
            return;

        Vector3 target = path[currentWaypoint];
        target.y = transform.position.y;

        Vector3 direction = target - transform.position;
        float distance = direction.magnitude;

        // Continues to the next point
        if (distance <= radius)
        {
            currentWaypoint++;
            return;
        }

        // Uses Kinematic Arrive to approach the point
        float speed = Mathf.Min(
            distance / timeToTarget, maxSpeed);

        // Smoothly rotates toward the next point
        Quaternion desiredRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            desiredRotation,
            turnSpeed * Time.deltaTime);

        // Waits until the leader is facing the point
        if (Vector3.Angle(transform.forward, direction) > 1f)
            return;

        float step = Mathf.Min(
            speed * Time.deltaTime, distance);

        transform.position += transform.forward * step;
    }

    // Displays the calculated A* path in the scene window
    void OnDrawGizmos()
    {
        if (path == null)
            return;

        Gizmos.color = Color.green;
        Vector3 previous = transform.position;

        for (int i = currentWaypoint; i < path.Count; i++)
        {
            Gizmos.DrawSphere(path[i], 0.08f);
            Gizmos.DrawLine(previous, path[i]);
            previous = path[i];
        }
    }
}
