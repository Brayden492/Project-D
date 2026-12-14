using UnityEngine;

// Controls enemy movement along the path and handles reaching the base
public class EnemyMovement : MonoBehaviour
{
    public Transform[] waypoints;
    private EnemyStats enemyStats;

    private int currentWaypoint = 0;

    public BaseHealth baseHealth;

    private WaveManager waveManager;

    private void Start()
    {
        enemyStats = GetComponent<EnemyStats>();
        waveManager = enemyStats.waveManager;
    }

    // Assigns the path the enemy will follow
    public void SetWaypoints(Transform[] newWaypoints)
    {
        waypoints = newWaypoints;
    }

    void Update()
    {
        if (currentWaypoint >= waypoints.Length)
            return;

        Transform target = waypoints[currentWaypoint];

        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        // Rotate toward the next waypoint
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }

        // Move toward the waypoint
        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            enemyStats.moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target.position) < 0.05f)
        {
            currentWaypoint++;

            if (currentWaypoint >= waypoints.Length)
            {
                enemyStats.ReachBase(baseHealth);
            }
        }
    }
}
