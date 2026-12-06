using System.Security.AccessControl;
using UnityEngine;

public class WinTrigger : MonoBehaviour
{
    public GameScreenManager screenManager;
    public playerMovement playerScript;
    public GameObject player;


    private void OnTriggerEnter(Collider other)
    {
        // displays the Win screen when the Player reaches the exit
        if (other.CompareTag("Player"))
        {
            player = other.gameObject;
            playerScript = player.GetComponent<playerMovement>();
            playerScript.enabled = false;
            
            Cursor.lockState = CursorLockMode.None;
            screenManager.ShowWinScreen();
        }
    }
}