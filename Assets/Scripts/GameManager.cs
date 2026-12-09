using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject mainMenu;
    public GameObject howToPlayPanel;
    public GameObject background;
    public GameObject pauseMenuPanel;

    [Header("Game Objects")]
    public GameObject player;
    public GameObject gameHUD;

    [Header("Cameras")]
    public Camera mainCamera;
    public Camera playerCamera;

    private bool isPaused = false;

    void Start()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;

        mainMenu.SetActive(true);
        howToPlayPanel.SetActive(false);
        background.SetActive(true);
        pauseMenuPanel.SetActive(false);

        player.SetActive(false);
        gameHUD.SetActive(false);

        mainCamera.enabled = true;
        playerCamera.enabled = false;
    }

    void Update()
    {
        // Press ESC to pause or resume the game
        if (player.activeSelf &&
            Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    // Open the How to Play screen
    public void ShowHowToPlay()
    {
        mainMenu.SetActive(false);
        howToPlayPanel.SetActive(true);
    }

    // Start the actual game
    public void StartGame()
    {
        mainMenu.SetActive(false);
        howToPlayPanel.SetActive(false);
        background.SetActive(false);
        pauseMenuPanel.SetActive(false);

        player.SetActive(true);
        gameHUD.SetActive(true);

        mainCamera.enabled = false;
        playerCamera.enabled = true;

        isPaused = false;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Pause the game
        public void PauseGame()
        {
            isPaused = true;
            pauseMenuPanel.SetActive(true);
            gameHUD.SetActive(false);

            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
        }

    // Resume playing
   public void ResumeGame()
        {
            isPaused = false;
            pauseMenuPanel.SetActive(false);
            gameHUD.SetActive(true);

            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
        }

    // Return to the main menu
    public void ReturnToMainMenu()
    {
        mainMenu.SetActive(true);
        howToPlayPanel.SetActive(false);
        background.SetActive(true);
        pauseMenuPanel.SetActive(false);

        player.SetActive(false);
        gameHUD.SetActive(false);

        mainCamera.enabled = true;
        playerCamera.enabled = false;

        isPaused = false;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
    }

    // Quit the game
    public void QuitGame()
    {
        Application.Quit();
    }
}
