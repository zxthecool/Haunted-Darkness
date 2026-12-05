using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ironBars : MonoBehaviour
{
    private GameObject player;
    private playerMovement playerScript;


    void OnTriggerStay(Collider other)
    {
        if (other.tag == "Player")
        {
            player = other.gameObject;
            playerScript = player.GetComponent<playerMovement>();
            if (playerScript.mouse)
            {
                transform.GetChild(0).gameObject.GetComponent<Collider>().enabled = false;
            }
            else
            {
                transform.GetChild(0).gameObject.GetComponent<Collider>().enabled = true;
            }
        }        
    }

}

