using UnityEngine;

public class WinTrigger : MonoBehaviour
{
    public GameScreenManager screenManager;

    private void OnTriggerEnter(Collider other)
    {
        // displays the Win screen when the Player reaches the exit
        if (other.CompareTag("Player"))
        {
            screenManager.ShowWinScreen();
        }
    }
}