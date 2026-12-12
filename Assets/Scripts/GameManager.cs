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

    private AudioListener mainListener;
    private AudioListener playerListener;

    private bool isPaused = false;
    private bool openedFromPause = false;
    private bool isGameOver = false;

    void Start()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;

        // Get Audio Listeners
        mainListener = mainCamera.GetComponent<AudioListener>();
        playerListener = playerCamera.GetComponent<AudioListener>();

       
        mainMenu.SetActive(true);
        background.SetActive(true);


        howToPlayPanel.SetActive(false);
        pauseMenuPanel.SetActive(false);
        gameOverPanel.SetActive(false);

      
        player.SetActive(false);
        gameHUD.SetActive(false);
        crystalText.SetActive(false);

        mainCamera.enabled = true;
        playerCamera.enabled = false;

        mainListener.enabled = true;
        playerListener.enabled = false;

    
        if (PlayerPrefs.GetInt("RestartGame", 0) == 1)
        {
            PlayerPrefs.DeleteKey("RestartGame");
            StartGame();
        }
    }

    void Update()
    {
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


    public void StartGame()
    {
        mainMenu.SetActive(false);
        howToPlayPanel.SetActive(false);
        background.SetActive(false);
        pauseMenuPanel.SetActive(false);
        gameOverPanel.SetActive(false);

        // Switch cameras
        mainCamera.enabled = false;
        playerCamera.enabled = true;

        // Switch Audio Listeners
        mainListener.enabled = false;
        playerListener.enabled = true;

        player.SetActive(true);
        gameHUD.SetActive(true);
        crystalText.SetActive(true);

        isPaused = false;
        openedFromPause = false;
        isGameOver = false;

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
    }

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

    public void GameOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;
        isPaused = false;

        mainMenu.SetActive(false);
        howToPlayPanel.SetActive(false);
        pauseMenuPanel.SetActive(false);

        gameHUD.SetActive(false);
        crystalText.SetActive(false);

        background.SetActive(true);
        gameOverPanel.SetActive(true);

        // Switch cameras
        mainCamera.enabled = true;
        playerCamera.enabled = false;

        // Switch Audio Listeners
        mainListener.enabled = true;
        playerListener.enabled = false;

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
    }

    public void TryAgain()
    {
        PlayerPrefs.SetInt("RestartGame", 1);

        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void GameOverMainMenu()
    {
        isGameOver = false;
        ReturnToMainMenu();
    }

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

        // Switch Audio Listeners
        mainListener.enabled = true;
        playerListener.enabled = false;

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
