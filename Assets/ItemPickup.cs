using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public playerMovement playerScript;
    public GameObject player;
    public int itemID;
    public int weaponID;
    public bool keyItem;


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
        if(other.tag == "Player" && weaponID == 0){
            if (keyItem)
            {
                playerScript.keyItems.Add(itemID);
                playerScript.PlayHealthPickupSound();
                //playerScript.PlayPickupSound();
                Destroy(gameObject);
            }
            else{
                playerScript.inventory.Add(itemID);
                playerScript.heldItem = itemID;
                playerScript.PlayPickupSound();
                Destroy(gameObject);
            }
        }
        else if(other.tag == "Player"&& weaponID != 0){
            playerScript.weapon = weaponID;
            playerScript.PlayPickupSound();
            Destroy(gameObject);
        }
    }
}
