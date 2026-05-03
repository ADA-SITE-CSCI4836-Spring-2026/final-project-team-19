using UnityEngine;

public class Coin : MonoBehaviour
{
    public float rotateSpeed = 90f;
    public float bobSpeed = 2f;
    public float bobHeight = 0.2f;
    public AudioClip coinSound;

    private Vector3 startPos;
    private bool collected = false;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime);

        float newY = startPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(
            transform.position.x,
            newY,
            transform.position.z
        );
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (collected) return;
        collected = true;

        Debug.Log("Coin triggered!");

        UIManager ui = Object.FindFirstObjectByType<UIManager>();
        if (ui != null) ui.AddCoin();

        // Hide coin visually but don't destroy yet
        GetComponent<MeshRenderer>().enabled = false;
        GetComponent<Collider>().enabled = false;

        // Play sound using your SoundManager!
        if (coinSound != null)
        {
            if (SoundManager.instance != null)
            {
                SoundManager.instance.PlaySound(coinSound);
                Debug.Log("Played sound via SoundManager, length: " + coinSound.length);
            }
            else
            {
                Debug.LogWarning("SoundManager instance is missing in the scene!");
            }

            Destroy(gameObject, coinSound.length);
        }
        else
        {
            Debug.LogError("coinSound is missing in the Inspector!");
            Destroy(gameObject);
        }
    }
}