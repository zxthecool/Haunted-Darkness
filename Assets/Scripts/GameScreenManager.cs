using UnityEngine;
using UnityEngine.SceneManagement;

public class GameScreenManager : MonoBehaviour
{
    public GameObject winPanel;
    public GameObject losePanel;
    public AudioSource audioSource;
    public AudioClip winSound;
    public AudioClip loseSound;

    void Start()
    {
        // hides both screens when the game begins
        winPanel.SetActive(false);
        losePanel.SetActive(false);

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ShowWinScreen()
    {
        Cursor.lockState = CursorLockMode.None;
        audioSource.PlayOneShot(winSound);

        winPanel.SetActive(true);
        losePanel.SetActive(false);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ShowLoseScreen()
    {

        //audioSource.PlayOneShot(winSound);
        
        losePanel.SetActive(true);
        winPanel.SetActive(false);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("TitleScreen");
    }
}