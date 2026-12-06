using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public playerMovement playerScript;
    public GameObject player;
    public bool extraHeart;
    // Start is called before the first frame update
    void Start()
    {
        //playerScript = player.GetComponent<playerMovement>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player"){
            player = other.gameObject;
            playerScript = player.GetComponent<playerMovement>();
            
            if(!playerScript.mouse){
                if (extraHeart)
                {
                    playerScript.maxPlayerHealth += 1;
                    playerScript.PlayExtraHealthPickupSound();
                    playerScript.playerHealth = playerScript.maxPlayerHealth;
                }
                else if(playerScript.playerHealth < playerScript.maxPlayerHealth){
                    playerScript.PlayHealthPickupSound();
                    playerScript.playerHealth += 1;
                }
                else
                {
                    playerScript.PlayHealthPickupSound();
                }
                Destroy(gameObject);
            }
            else 
            {
                if (extraHeart){
                    playerScript.storedPlayerMaxHealth += 1;
                    playerScript.PlayExtraHealthPickupSound();
                    playerScript.storedPlayerHealth = playerScript.storedPlayerMaxHealth;
                }
                else if(playerScript.playerHealth < playerScript.maxPlayerHealth){
                    playerScript.PlayHealthPickupSound();
                    playerScript.playerHealth += 1;
                }
                else
                {
                    playerScript.PlayHealthPickupSound();
                }
                Destroy(gameObject);
            }
        }
    }
}
