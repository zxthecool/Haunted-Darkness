using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

public class mouseArea : MonoBehaviour
{
    public playerMovement playerScript;
    public GameObject player;


    void OnTriggerStay(Collider other)
    {
        if (other.tag == "Player") //&& !cooldown)
        {
            player = other.gameObject;
            playerScript = player.GetComponent<playerMovement>();
            
            playerScript.mouseArea = true;
        }
    }


}
