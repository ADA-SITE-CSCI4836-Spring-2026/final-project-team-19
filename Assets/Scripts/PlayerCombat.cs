using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public Transform attackPoint;
    public float attackRange = 2.5f;
    public float splashRange = 2.5f;
    public LayerMask enemyLayer;

    private UIManager ui;
    private Animator animator;

    void Start()
    {
        ui = Object.FindFirstObjectByType<UIManager>();
        animator = GetComponentInChildren<Animator>();

        // DEBUG CHECK: If layer mask is 0, it means it's set to "Nothing" in the inspector.
        if (enemyLayer.value == 0)
        {
            Debug.LogError("⚠️ COMBAT ERROR: 'Enemy Layer' is set to 'Nothing' in the PlayerInspector! You cannot hit anything.");
        }
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
            SingleAttack();

        if (Input.GetMouseButtonDown(1))
            SplashAttack();
    }

    void SingleAttack()
    {
        if (attackPoint == null)
        {
            Debug.LogError("⚠️ COMBAT ERROR: AttackPoint is empty in the Inspector!");
            return;
        }

        if (ui != null) ui.UseEndurance(1f);
        if (animator != null) animator.SetTrigger("Attack");

        Debug.Log("[Combat] Firing Single Attack...");

        // Visual debug: Draws a red line in the Scene view for 2 seconds so you can see where you are aiming
        Debug.DrawRay(attackPoint.position, attackPoint.forward * attackRange, Color.red, 2f);

        RaycastHit hit;
        bool rayhit = Physics.Raycast(
            attackPoint.position,
            attackPoint.forward,
            out hit,
            attackRange,
            enemyLayer
        );

        if (rayhit)
        {
            Debug.Log("[Combat] SUCCESS! Raycast hit: " + hit.collider.gameObject.name);
            EnemyHealth enemy = hit.collider.GetComponent<EnemyHealth>();

            if (enemy != null)
            {
                enemy.TakeHit();
            }
            else
            {
                Debug.LogWarning($"[Combat] Hit '{hit.collider.name}', but it doesn't have an EnemyHealth script attached!");
            }
        }
        else
        {
            Debug.Log($"[Combat] MISSED. Ray went {attackRange} units forward but hit nothing on the selected Enemy Layer.");
        }
    }

    void SplashAttack()
    {
        if (attackPoint == null) return;

        if (ui == null || !ui.HasEnoughEndurance(80f))
        {
            Debug.Log("[Combat] Splash failed: Need 80+ endurance.");
            return;
        }

        ui.UseEndurance(80f);
        if (animator != null) animator.SetTrigger("Splash");

        Debug.Log($"[Combat] Firing Splash Attack with radius {splashRange}...");

        Collider[] hits = Physics.OverlapSphere(
            attackPoint.position,
            splashRange,
            enemyLayer
        );

        Debug.Log($"[Combat] Splash scan complete. Found {hits.Length} valid targets on the Enemy Layer.");

        if (hits.Length == 0)
        {
            Debug.LogWarning("[Combat] Splash hit 0 enemies. Are they close enough? Are they on the right layer?");
        }

        foreach (Collider col in hits)
        {
            Debug.Log("[Combat] Splash hit: " + col.gameObject.name);
            EnemyHealth enemy = col.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.Die();
            }
            else
            {
                Debug.LogWarning($"[Combat] Overlap hit '{col.gameObject.name}', but it has no EnemyHealth script!");
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawRay(attackPoint.position, attackPoint.forward * attackRange);
        Gizmos.color = new Color(1, 1, 0, 0.3f); // Transparent yellow
        Gizmos.DrawSphere(attackPoint.position, splashRange); // Changed to solid sphere so it's easier to see
    }
}