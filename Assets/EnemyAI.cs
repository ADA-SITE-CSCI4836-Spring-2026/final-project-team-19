using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float speed = 2.5f;
    public float damagePerSecond = 10f;
    public float attackRange = 1.5f;

    private Transform player;
    private UIManager ui;
    private Animator animator;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");

        if (p == null)
            Debug.LogError("EnemyAI: Player not found! Check Player tag.");
        else
            player = p.transform;

        ui = Object.FindFirstObjectByType<UIManager>();

        // Find animator on child model
        animator = GetComponentInChildren<Animator>();

        if (animator == null)
            Debug.LogWarning("EnemyAI: No Animator found on enemy model!");
    }

    void Update()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist > attackRange)
        {
            // Chase player
            transform.LookAt(new Vector3(
                player.position.x,
                transform.position.y,
                player.position.z
            ));

            transform.position = Vector3.MoveTowards(
                transform.position,
                player.position,
                speed * Time.deltaTime
            );

            // Walking
            if (animator != null)
                animator.SetFloat("Speed", 1f);
        }
        else
        {
            // In attack range — stop moving
            if (animator != null)
                animator.SetFloat("Speed", 0f);

            // Damage player
            if (ui != null)
                ui.TakeDamage(damagePerSecond * Time.deltaTime);
        }
    }
}