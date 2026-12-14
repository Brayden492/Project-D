using UnityEngine;

// Handles tower targeting and rotation and attacking and playing attack effects
public class TowerAttack : MonoBehaviour
{
    public float attackRange = 5f;
    public float attackDamage = 10f;
    public float attackCooldown = 1f;

    private Transform target;
    private float attackTimer = 0f;

    public ParticleSystem muzzleFlash;
    public AudioSource gunshotAudio;

    void Update()
    {
        FindTarget();

        if (target == null)
            return;

        RotateTowardsTarget();

        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0f)
        {
            Attack();
            attackTimer = attackCooldown;
        }
    }

    // Finds the closest enemy currently within the towers attack range
    void FindTarget()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        target = null;

        float closestDistance = attackRange;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                target = enemy.transform;
            }
        }
    }

    // Rotates the tower to face its current target
    void RotateTowardsTarget()
    {
        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                5f * Time.deltaTime
            );
        }
    }

    // Attacks the target and plays visual and sound effects and applies damage
    void Attack()
    {
        if (muzzleFlash != null)
            muzzleFlash.Play();

        if (gunshotAudio != null)
        {
            gunshotAudio.Play();
        }

        EnemyStats enemyStats = target.GetComponent<EnemyStats>();

        if (enemyStats != null)
        {
            enemyStats.TakeDamage(attackDamage);
        }
    }
}
