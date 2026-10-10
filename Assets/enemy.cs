using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemy : MonoBehaviour
{
    public playerMovement playerScript;
    public GameObject player;
    // Start is called before the first frame update
    void Start()
    {
        playerScript = player.GetComponent<playerMovement>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player" && !playerScript.playerHit){
            playerScript.playerHealth -= 1;
            playerScript.playerHit = true;
        }

    }
}
