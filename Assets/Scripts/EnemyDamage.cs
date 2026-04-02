using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    [SerializeField] private int damageAmount = 10;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float airborneAttackHeightTolerance = 5f;
    [SerializeField] private float damageCooldown = 0.4f;
    [SerializeField] private float visionRange = 14f;
    [SerializeField] private LayerMask visibilityBlockers = ~0;

    private float nextDamageTime = 0f;
    private Transform player;
    private PlayerHealth playerHealth;
    private Collider playerCollider;

    void Start()
    {
        CachePlayerReferences();
    }

    void Update()
    {
        if (player == null || playerHealth == null)
        {
            CachePlayerReferences();
            return;
        }

        if (!CanSeePlayer()) return;

        Vector3 enemyPos = transform.position;
        Vector3 targetPos = GetPlayerTargetPoint();
        Vector2 enemyXZ = new Vector2(enemyPos.x, enemyPos.z);
        Vector2 playerXZ = new Vector2(targetPos.x, targetPos.z);

        float horizontalDistance = Vector2.Distance(enemyXZ, playerXZ);
        float verticalDifference = Mathf.Abs(targetPos.y - enemyPos.y);

        if (horizontalDistance <= attackRange
            && verticalDifference <= airborneAttackHeightTolerance
            && Time.time >= nextDamageTime)
        {
            playerHealth.TakeDamage(damageAmount);
            nextDamageTime = Time.time + damageCooldown;
            Debug.Log("Player damaged by enemy");
        }
    }

    private void CachePlayerReferences()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject == null)
        {
            player = null;
            playerHealth = null;
            playerCollider = null;
            return;
        }

        player = playerObject.transform;
        playerHealth = playerObject.GetComponent<PlayerHealth>();
        playerCollider = playerObject.GetComponent<Collider>();
    }

    private Vector3 GetPlayerTargetPoint()
    {
        if (playerCollider != null)
        {
            return playerCollider.bounds.center;
        }

        return player.position;
    }

    private bool CanSeePlayer()
    {
        Vector3 origin = transform.position + Vector3.up * 0.9f;
        Vector3 targetPoint = GetPlayerTargetPoint();
        Vector3 toTarget = targetPoint - origin;

        if (toTarget.sqrMagnitude > visionRange * visionRange)
        {
            return false;
        }

        RaycastHit hit;
        if (Physics.Raycast(origin, toTarget.normalized, out hit, toTarget.magnitude, visibilityBlockers, QueryTriggerInteraction.Ignore))
        {
            return hit.transform == player || hit.transform.IsChildOf(player);
        }

        return true;
    }
}