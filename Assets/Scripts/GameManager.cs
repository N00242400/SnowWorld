using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject mainMenu;
    public GameObject howToPlayPanel;
    public GameObject background;
    public GameObject pauseMenuPanel;
    public GameObject gameOverPanel;

    [Header("Game Objects")]
    public GameObject player;
    public GameObject gameHUD;
    public GameObject crystalText;

    [Header("Cameras")]
    public Camera mainCamera;
    public Camera playerCamera;

    private bool isPaused = false;
    private bool openedFromPause = false;
    private bool isGameOver = false;

    void Start()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;

        // Show main menu and background
        mainMenu.SetActive(true);
        background.SetActive(true);

        // Hide other panels
        howToPlayPanel.SetActive(false);
        pauseMenuPanel.SetActive(false);
        gameOverPanel.SetActive(false);

        // Hide gameplay objects
        player.SetActive(false);
        gameHUD.SetActive(false);
        crystalText.SetActive(false);

        // Main menu camera
        mainCamera.enabled = true;
        playerCamera.enabled = false;

        // Automatically start gameplay after Try Again
        if (PlayerPrefs.GetInt("RestartGame", 0) == 1)
        {
            PlayerPrefs.DeleteKey("RestartGame");
            StartGame();
        }
    }

    void Update()
    {
        // ESC pauses or resumes gameplay
        if (player.activeSelf &&
            !isGameOver &&
            Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    // SHOW HOW TO PLAY
    public void ShowHowToPlay()
    {
        openedFromPause = isPaused;

        mainMenu.SetActive(false);
        pauseMenuPanel.SetActive(false);
        howToPlayPanel.SetActive(true);

        background.SetActive(true);
        crystalText.SetActive(false);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
    }

    // BACK FROM HOW TO PLAY
    public void BackFromHowToPlay()
    {
        howToPlayPanel.SetActive(false);

        if (openedFromPause)
        {
            pauseMenuPanel.SetActive(true);
            mainMenu.SetActive(false);
            background.SetActive(false);
        }
        else
        {
            mainMenu.SetActive(true);
            background.SetActive(true);
            pauseMenuPanel.SetActive(false);
        }

        Time.timeScale = 0f;
    }

    // START GAME
    public void StartGame()
    {
        mainMenu.SetActive(false);
        howToPlayPanel.SetActive(false);
        background.SetActive(false);
        pauseMenuPanel.SetActive(false);
        gameOverPanel.SetActive(false);

        player.SetActive(true);
        gameHUD.SetActive(true);
        crystalText.SetActive(true);

        mainCamera.enabled = false;
        playerCamera.enabled = true;

        isPaused = false;
        openedFromPause = false;
        isGameOver = false;

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // PAUSE GAME
    public void PauseGame()
    {
        isPaused = true;

        howToPlayPanel.SetActive(false);
        pauseMenuPanel.SetActive(true);
        gameHUD.SetActive(false);

        background.SetActive(false);
        crystalText.SetActive(false);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
    }

    // RESUME GAME
    public void ResumeGame()
    {
        isPaused = false;
        openedFromPause = false;

        howToPlayPanel.SetActive(false);
        pauseMenuPanel.SetActive(false);
        mainMenu.SetActive(false);

        background.SetActive(false);
        gameHUD.SetActive(true);
        crystalText.SetActive(true);

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // GAME OVER
    public void GameOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;
        isPaused = false;

        // Hide other menus and HUD
        mainMenu.SetActive(false);
        howToPlayPanel.SetActive(false);
        pauseMenuPanel.SetActive(false);

        gameHUD.SetActive(false);
        crystalText.SetActive(false);

        // Show Game Over screen
        background.SetActive(true);
        gameOverPanel.SetActive(true);

        // Switch to menu camera
        mainCamera.enabled = true;
        playerCamera.enabled = false;

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
    }

    // TRY AGAIN
    public void TryAgain()
    {
        PlayerPrefs.SetInt("RestartGame", 1);

        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    // GAME OVER - RETURN TO MAIN MENU
    public void GameOverMainMenu()
    {
        isGameOver = false;
        ReturnToMainMenu();
    }

    // RETURN TO MAIN MENU
    public void ReturnToMainMenu()
    {
        mainMenu.SetActive(true);
        howToPlayPanel.SetActive(false);
        background.SetActive(true);
        pauseMenuPanel.SetActive(false);
        gameOverPanel.SetActive(false);

        player.SetActive(false);
        gameHUD.SetActive(false);
        crystalText.SetActive(false);

        mainCamera.enabled = true;
        playerCamera.enabled = false;

        isPaused = false;
        openedFromPause = false;
        isGameOver = false;

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
