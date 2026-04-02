using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    [SerializeField] private int damageAmount = 10;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float damageCooldown = 0.4f;

    private float nextDamageTime = 0f;
    private Transform player;
    private PlayerHealth playerHealth;

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
            playerHealth = playerObject.GetComponent<PlayerHealth>();
        }
    }

    void Update()
    {
        if (player == null || playerHealth == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= attackRange && Time.time >= nextDamageTime)
        {
            playerHealth.TakeDamage(damageAmount);
            nextDamageTime = Time.time + damageCooldown;
            Debug.Log("Player damaged by nearby enemy");
        }
    }
}