
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI References")]
    public GameObject startPanel;
    public GameObject gameOverPanel;
    public GameObject pausePanel;

    public TMP_Text timerText;
    public TMP_Text resultText;

    public Button playButton;
    public Button retryButton;
    public Button resumeButton;
    public Button pauseExitButton;

    [Header("Player")]
    public GameObject player;

    [Header("Game Settings")]
    public float timeLimit = 60f;

    private float timeRemaining;
    private bool gameStarted = false;
    private bool gameEnded = false;
    private bool isPaused = false;

    private Vector3 startingPosition;
    private Quaternion startingRotation;

    private Rigidbody playerRigidbody;
    private BallController ballController;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (player == null)
        {
            Debug.LogError("Player is not assigned!");
            return;
        }

        startingPosition = player.transform.position;
        startingRotation = player.transform.rotation;

        playerRigidbody = player.GetComponent<Rigidbody>();
        ballController = player.GetComponent<BallController>();

        Time.timeScale = 0f;

        startPanel.SetActive(true);
        gameOverPanel.SetActive(false);
        pausePanel.SetActive(false);

        if (resultText != null)
            resultText.text = "";

        timeRemaining = timeLimit;
        UpdateTimerDisplay();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (playButton != null)
            playButton.onClick.AddListener(StartGame);

        if (retryButton != null)
            retryButton.onClick.AddListener(RetryGame);

        if (resumeButton != null)
            resumeButton.onClick.AddListener(ResumeGame);

        if (pauseExitButton != null)
            pauseExitButton.onClick.AddListener(ExitGame);

        Debug.Log("Ready! Press ENTER to start.");
    }

    void Update()
    {
        // Start screen
        if (!gameStarted && !gameEnded)
        {
            if (Input.GetKeyDown(KeyCode.Return) ||
                Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                StartGame();
            }

            return;
        }

        // Game over screen
        if (gameEnded)
        {
            if (Input.GetKeyDown(KeyCode.Return) ||
                Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                RetryGame();
            }

            return;
        }

        // Pause and resume using ESC
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();

            return;
        }

        // Stop timer while paused
        if (isPaused)
            return;

        // Game timer
        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            UpdateTimerDisplay();
            LoseGame();
            return;
        }

        UpdateTimerDisplay();
    }

    void UpdateTimerDisplay()
    {
        if (timerText == null)
            return;

        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);

        timerText.text = string.Format(
            "Time: {0:00}:{1:00}",
            minutes,
            seconds
        );
    }

    public void StartGame()
    {
        if (gameStarted || gameEnded)
            return;

        BeginGame();
    }

    void BeginGame()
    {
        startPanel.SetActive(false);
        gameOverPanel.SetActive(false);
        pausePanel.SetActive(false);

        if (resultText != null)
            resultText.text = "";

        timeRemaining = timeLimit;

        gameStarted = true;
        gameEnded = false;
        isPaused = false;

        Time.timeScale = 1f;

        // Lock mouse for camera control
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayBackgroundMusic();

        UpdateTimerDisplay();

        Debug.Log("GAME STARTED!");
    }

    // PAUSE GAME
    public void PauseGame()
    {
        if (!gameStarted || gameEnded || isPaused)
            return;

        isPaused = true;

        Time.timeScale = 0f;

        pausePanel.SetActive(true);

        // Show mouse for menu interaction
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("GAME PAUSED!");
    }

    // RESUME GAME
    public void ResumeGame()
    {
        if (!isPaused)
            return;

        isPaused = false;

        pausePanel.SetActive(false);

        Time.timeScale = 1f;

        // Hide mouse and restore camera control
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("GAME RESUMED!");
    }

    // EXIT GAME
    public void ExitGame()
    {
        Time.timeScale = 1f;

        Debug.Log("GAME CLOSED!");

        Application.Quit();
    }

    public void WinGame()
    {
        if (!gameStarted || gameEnded)
            return;

        EndGame("YOU WIN!");
    }

    void LoseGame()
    {
        if (!gameStarted || gameEnded)
            return;

        EndGame("TIME'S UP!");
    }

    void EndGame(string message)
    {
        gameStarted = false;
        gameEnded = true;
        isPaused = false;

        pausePanel.SetActive(false);

        resultText.text = message;
        resultText.gameObject.SetActive(true);

        gameOverPanel.SetActive(true);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopBackgroundMusic();

            if (message == "YOU WIN!")
                AudioManager.Instance.PlayWinSound();
            else
                AudioManager.Instance.PlayGameOverSound();
        }

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("GAME ENDED: " + message);
    }

    // RETRY GAME
    public void RetryGame()
    {
        if (player == null)
            return;

        Time.timeScale = 1f;
        isPaused = false;

        pausePanel.SetActive(false);

        // Clear saved checkpoint
        if (ballController != null)
            ballController.ResetCheckpoint();

        // Reset all checkpoint objects
        Checkpoint[] checkpoints =
            FindObjectsByType<Checkpoint>(FindObjectsSortMode.None);

        foreach (Checkpoint checkpoint in checkpoints)
        {
            checkpoint.ResetCheckpoint();
        }

        // Reset player position
        player.transform.position = startingPosition;
        player.transform.rotation = startingRotation;

        if (playerRigidbody != null)
        {
            playerRigidbody.linearVelocity = Vector3.zero;
            playerRigidbody.angularVelocity = Vector3.zero;

            playerRigidbody.position = startingPosition;
            playerRigidbody.rotation = startingRotation;
        }

        Physics.SyncTransforms();

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopBackgroundMusic();
            AudioManager.Instance.PlayRetrySound();
        }

        BeginGame();

        Debug.Log("RETRY: ALL CHECKPOINTS RESET!");
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (Instance == this)
            Instance = null;
    }
}
