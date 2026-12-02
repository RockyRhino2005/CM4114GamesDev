using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public GameObject player;
    public GameObject playerUI;
    public GameObject mainMenuUI;
    public GameObject menuCamera;

    public AudioSource audioSource;

    public enum Difficulty
    {
        Easy,
        Medium,
        Hard
    }

    public static Difficulty difficulty = Difficulty.Medium;

    void Start()
    {
        // Ensure the main menu is active and the player is inactive at the start
        mainMenuUI.SetActive(true);
        player.SetActive(false);
        playerUI.SetActive(false);
        menuCamera.SetActive(true);

        Time.timeScale = 0f;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void StartGame()
    {
        // Activate the player and UI, deactivate the main menu and camera
        player.SetActive(true);
        playerUI.SetActive(true);
        mainMenuUI.SetActive(false);
        menuCamera.SetActive(false);

        Time.timeScale = 1f;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void SetDifficulty(int difficultyIndex)
    {
        // Set the difficulty based on the selected index
        switch (difficultyIndex)
        {
            case 0:
                difficulty = Difficulty.Easy;
                break;
            case 1:
                difficulty = Difficulty.Medium;
                break;
            case 2:
                difficulty = Difficulty.Hard;
                break;
            default:
                difficulty = Difficulty.Medium;
                break;
        }
    }

    public void SetVolume(float volume)
    {
        // Set the audio source volume based on the slider value
        audioSource.volume = volume;
    }
}
