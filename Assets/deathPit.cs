using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class deathPit : MonoBehaviour
{
    public Transform respawnPoint;
    public playerMovement playerScript;
    public GameObject player;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        //player = other.gameObject;

        if(other.tag == "Player")
        {
            player = other.gameObject;
            playerScript = player.GetComponent<playerMovement>();
            playerScript.playerHealth -= 1;
            playerScript.startPos = respawnPoint.position;
            //playerScript.enabled = false;
            //player.transform.position = respawnPoint.transform.position;
            //playerScript.enabled = true;
        }
    }

}
