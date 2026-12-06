using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mouseHole : MonoBehaviour
{
    private GameObject player;
    private playerMovement playerScript;
    public Transform exitHole;
    private bool cooldown = false;

    void OnTriggerStay(Collider other)
    {
        if (other.tag == "Player" && !cooldown)
        {
            player = other.gameObject;
            playerScript = player.GetComponent<playerMovement>();
            if (playerScript.mouse)
            {
                player.GetComponent<CharacterController>().enabled = false;
                player.transform.position = exitHole.position;
                //Vector2 xzRot = new Vector2(player.transform.rotation.x, player.transform.rotation.z);
                player.transform.eulerAngles = new Vector3(0, exitHole.rotation.eulerAngles.y, 0);
                player.GetComponent<CharacterController>().enabled = true;

                playerScript.PlayMouseHoleSound();
                
                playerScript.mouseArea = false;
                cooldown = true;
                Invoke("colRefresh", 2);
            }
        }        
    }

    void colRefresh()
    {
        cooldown = false;
    }

}
