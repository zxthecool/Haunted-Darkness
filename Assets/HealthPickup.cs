using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthPickup : MonoBehaviour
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
        if(other.tag == "Player"){
            if(playerScript.playerHealth < 3){
                playerScript.playerHealth += 1;
            }
            Destroy(gameObject);
        }
    }
}
