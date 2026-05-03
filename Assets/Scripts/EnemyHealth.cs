using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    private int hitsLeft = 2;

    void Start()
    {
        hitsLeft = 2;
        Debug.Log(gameObject.name + " spawned with " + hitsLeft + " hits");
    }

    public void TakeHit()
    {
        hitsLeft--;
        Debug.Log(gameObject.name + " hit! Hits remaining: " + hitsLeft);

        if (hitsLeft <= 0)
            Die();
    }

    public void Die()
    {
        UIManager ui = Object.FindFirstObjectByType<UIManager>();
        if (ui != null) ui.AddTime(5f);

        Debug.Log(gameObject.name + " died!");
        Destroy(gameObject);
    }
}