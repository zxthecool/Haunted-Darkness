using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public playerMovement playerScript;
    public GameObject player;
    public int itemID;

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
            playerScript.inventory.Add(itemID);
            Destroy(gameObject);
        }
    }
}
