using UnityEngine;

public class SlimeAI : MonoBehaviour
{
    // player reference
    public Transform player;

    // slime movement settings
    public float detectionRange = 6f;
    public float chaseSpeed = 3f;
    public float returnSpeed = 2f;
    public float stoppingDistance = 0.8f;
    public float timeToTarget = 0.25f;
    public float turnSpeed = 180f;

    // remembers the slime's starting area
    private Vector3 startingPosition;

    void Start()
    {
        startingPosition = transform.position;
    }

    void Update()
    {
        if (player == null)
            return;

        float playerDistance = Vector3.Distance(
            transform.position,
            player.position
        );

        // chases the player when they are close and visible
        if (playerDistance <= detectionRange && CanSeePlayer())
        {
            MoveTowards(
                player.position,
                chaseSpeed,
                stoppingDistance
            );
        }
        else
        {
            // returns to its starting area
            MoveTowards(
                startingPosition,
                returnSpeed,
                0.2f
            );
        }
    }

    void MoveTowards(
        Vector3 target,
        float maxSpeed,
        float stopDistance)
    {
        target.y = transform.position.y;

        Vector3 direction = target - transform.position;
        float distance = direction.magnitude;

        if (distance <= stopDistance)
            return;

        // Kinematic Arrive movement
        float speed = Mathf.Min(
            distance / timeToTarget,
            maxSpeed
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
            distance - stopDistance
        );

        transform.position += direction.normalized * step;
    }

    bool CanSeePlayer()
    {
        // checks whether a wall is between the slime and player
        Vector3 slimePosition =
            transform.position + Vector3.up * 0.5f;

        Vector3 playerPosition =
            player.position + Vector3.up * 0.5f;

        if (Physics.Linecast(
            slimePosition,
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
        // displays the detection range
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(
            transform.position,
            detectionRange
        );
    }
}