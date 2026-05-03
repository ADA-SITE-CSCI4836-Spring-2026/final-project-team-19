using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Spawning & Difficulty")]
    public GameObject coinPrefab;
    public GameObject enemyPrefab;
    public GameObject difficultyPanel;
    public float spawnRadius = 15f;

    [Header("Bars")]
    public Image healthFill;
    public Image enduranceFill;

    [Header("Texts")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI coinText;

    [Header("Values")]
    public float maxHealth = 100f;
    public float maxEndurance = 100f;

    [HideInInspector] public float timeLeft = 120f;
    [HideInInspector] public int coinsNeeded = 5;

    [Header("Checkpoint")]
    public Transform checkpoint;
    public Transform playerTransform;

    [Header("Panels")]
    public GameObject youLostPanel;
    public GameObject youWinPanel;
    public GameObject startMenuPanel;

    // Runtime values
    private float health;
    private float endurance;
    private int coins;
    private float enduranceRegenTimer = 0f;
    private bool isDead = false;
    private bool gameOver = false;

    [HideInInspector] public bool isRunning = false;

    // Static flag to remember if we are restarting directly to the difficulty menu
    private static bool skipStartMenu = false;

    void Start()
    {
        // Force hide win/loss panels
        if (youLostPanel != null) youLostPanel.SetActive(false);
        if (youWinPanel != null) youWinPanel.SetActive(false);

        // Check if we just hit the "Play Again" button after winning
        if (skipStartMenu)
        {
            if (startMenuPanel != null) startMenuPanel.SetActive(false);
            if (difficultyPanel != null) difficultyPanel.SetActive(true);
            skipStartMenu = false; // Reset the flag
        }
        else
        {
            if (startMenuPanel != null) startMenuPanel.SetActive(true);
            if (difficultyPanel != null) difficultyPanel.SetActive(false);
        }

        // Pause game at start and free the mouse
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Reset values
        health = maxHealth;
        endurance = maxEndurance;
        coins = 0;
        gameOver = false;
        isDead = false;

        Debug.Log("UIManager started.");
    }

    void Update()
    {
        // Stop logic if paused in a menu or the game has ended
        if (gameOver || Time.timeScale == 0f) return;

        // Timer
        timeLeft -= Time.deltaTime;
        timeLeft = Mathf.Max(timeLeft, 0f);

        if (timerText != null)
            timerText.text = "Time: " + Mathf.CeilToInt(timeLeft);

        if (coinText != null)
            coinText.text = "Coins: " + coins + " / " + coinsNeeded;

        // Health bar
        if (healthFill != null)
        {
            Vector3 scale = healthFill.transform.localScale;
            scale.x = Mathf.Clamp01(health / maxHealth);
            healthFill.transform.localScale = scale;
        }

        // Endurance bar
        if (enduranceFill != null)
        {
            Vector3 scale = enduranceFill.transform.localScale;
            scale.x = Mathf.Clamp01(endurance / maxEndurance);
            enduranceFill.transform.localScale = scale;
        }

        // Endurance regen: +1% every 2 seconds ONLY if not running
        if (!isRunning)
        {
            enduranceRegenTimer += Time.deltaTime;
            if (enduranceRegenTimer >= 2f)
            {
                enduranceRegenTimer = 0f;
                endurance = Mathf.Min(endurance + 1f, maxEndurance);
            }
        }
        else
        {
            enduranceRegenTimer = 0f;
        }

        // Lose conditions
        if (timeLeft <= 0f)
        {
            ShowLost();
            return;
        }

        if (health <= 0f && !isDead)
        {
            isDead = true;
            ShowLost();
            return;
        }

        // Win condition
        if (coins >= coinsNeeded)
        {
            ShowWin();
            return;
        }
    }

    // --- MAIN MENU BUTTON METHODS ---

    public void StartGame()
    {
        if (startMenuPanel != null) startMenuPanel.SetActive(false);
        if (difficultyPanel != null) difficultyPanel.SetActive(true);
    }

    public void SelectEasy()
    {
        coinsNeeded = 5;
        timeLeft = 120f;
        StartRun(10, 3); // Spawns 10 coins, makes it easy to find 5
    }

    public void SelectMedium()
    {
        coinsNeeded = 5;
        timeLeft = 90f;
        StartRun(7, 5); // Spawns 7 coins
    }

    public void SelectHard()
    {
        coinsNeeded = 5;
        timeLeft = 60f;
        StartRun(5, 5); // Spawns exactly 5, must find all
    }

    // --- RUN LOGIC ---

    private void StartRun(int coinsToSpawn, int enemiesToSpawn)
    {
        if (difficultyPanel != null) difficultyPanel.SetActive(false);

        // Unpause the game and lock the mouse for gameplay
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Spawn objects (Y-offset is 1f for coins so they float, 0f for enemies)
        SpawnObjects(coinPrefab, coinsToSpawn, 1f);
        SpawnObjects(enemyPrefab, enemiesToSpawn, 0f);

        Debug.Log($"Game Started! Need {coinsNeeded} coins. Time: {timeLeft}s");
    }

    private void SpawnObjects(GameObject prefab, int count, float yOffset)
    {
        if (prefab == null)
        {
            Debug.LogError("Missing Prefab! Check the UIManager Inspector slots.");
            return;
        }

        for (int i = 0; i < count; i++)
        {
            float randomX = UnityEngine.Random.Range(-spawnRadius, spawnRadius);
            float randomZ = UnityEngine.Random.Range(-spawnRadius, spawnRadius);

            Vector3 spawnPos = new Vector3(randomX, yOffset, randomZ);
            Instantiate(prefab, spawnPos, Quaternion.identity);
        }
    }

    // --- GAMEPLAY HELPERS ---

    public void TakeDamage(float amount)
    {
        if (isDead || gameOver) return;
        health -= amount;
        health = Mathf.Clamp(health, 0f, maxHealth);
    }

    public void UseEndurance(float amount)
    {
        if (gameOver) return;
        endurance -= amount;
        endurance = Mathf.Clamp(endurance, 0f, maxEndurance);
    }

    public bool HasEnoughEndurance(float amount)
    {
        return endurance >= amount;
    }

    public void AddCoin()
    {
        if (gameOver) return;
        coins++;
    }

    public void AddTime(float seconds)
    {
        if (gameOver) return;
        timeLeft += seconds;
    }

    public void SetCheckpoint(Transform newCheckpoint)
    {
        checkpoint = newCheckpoint;
    }

    // --- ENDGAME METHODS ---

    void ShowWin()
    {
        gameOver = true;
        Time.timeScale = 0f;
        if (youWinPanel != null)
        {
            youWinPanel.SetActive(true);
            youWinPanel.transform.SetAsLastSibling();
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void ShowLost()
    {
        gameOver = true;
        Time.timeScale = 0f;
        if (youLostPanel != null)
        {
            youLostPanel.SetActive(true);
            youLostPanel.transform.SetAsLastSibling();
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // --- RESTART METHODS ---

    // Standard restart (goes back to main Start screen)
    public void RestartGame()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Quick restart (skips Start screen, goes to Difficulty screen)
    public void RestartToDifficulty()
    {
        skipStartMenu = true;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}