using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public Transform[] waypoints;
    private EnemyStats enemyStats;

    private int currentWaypoint = 0;

    public BaseHealth baseHealth;

    private void Start()
    {
        enemyStats = GetComponent<EnemyStats>();
    }

    public void SetWaypoints(Transform[] newWaypoints)
    {
        waypoints = newWaypoints;
    }

    void Update()
    {
        if (currentWaypoint >= waypoints.Length)
            return;

        Transform target = waypoints[currentWaypoint];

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
                baseHealth.TakeDamage(enemyStats.baseDamage);
                Destroy(gameObject);
            }
        }
    }
}
