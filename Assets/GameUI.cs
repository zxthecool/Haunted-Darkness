using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameUI : MonoBehaviour
{
    public playerMovement playerScript;
    public GameObject player;
    private Transform weaponUI;
    private Transform itemUI;
    private Transform healthBar;
    private Transform keys;

    // Start is called before the first frame update
    void Start()
    {
        playerScript = player.GetComponent<playerMovement>();
        weaponUI = transform.GetChild(0);
        itemUI = transform.GetChild(1);
        healthBar = transform.GetChild(2);
        keys = transform.GetChild(3);
    }

    // Update is called once per frame
    void Update()
    {

        switch(playerScript.weapon){
            case 0:
                weaponUI.GetChild(0).gameObject.SetActive(false);
            break;
            case 1:
                weaponUI.GetChild(0).gameObject.SetActive(true);
            break;
        }

        switch(playerScript.heldItem){
            case 0:
                itemUI.GetChild(0).gameObject.SetActive(false);
                itemUI.GetChild(1).gameObject.SetActive(false);
                itemUI.GetChild(2).gameObject.SetActive(false);
                itemUI.GetChild(3).gameObject.SetActive(false);
                itemUI.GetChild(4).gameObject.SetActive(false);
            break;
            case 1:
                itemUI.GetChild(0).gameObject.SetActive(true);
                itemUI.GetChild(1).gameObject.SetActive(false);
                itemUI.GetChild(2).gameObject.SetActive(false);
                itemUI.GetChild(3).gameObject.SetActive(false);
                itemUI.GetChild(4).gameObject.SetActive(false);
            break;
            case 2:
                itemUI.GetChild(0).gameObject.SetActive(false);
                itemUI.GetChild(1).gameObject.SetActive(true);
                itemUI.GetChild(2).gameObject.SetActive(false);
                itemUI.GetChild(3).gameObject.SetActive(false);
                itemUI.GetChild(4).gameObject.SetActive(false);
            break;
            case 3:
                itemUI.GetChild(0).gameObject.SetActive(false);
                itemUI.GetChild(1).gameObject.SetActive(false);
                itemUI.GetChild(2).gameObject.SetActive(true);
                itemUI.GetChild(3).gameObject.SetActive(false);
                itemUI.GetChild(4).gameObject.SetActive(false);
            break;
            case 4:
                itemUI.GetChild(0).gameObject.SetActive(false);
                itemUI.GetChild(1).gameObject.SetActive(false);
                itemUI.GetChild(2).gameObject.SetActive(false);
                itemUI.GetChild(3).gameObject.SetActive(true);
                itemUI.GetChild(4).gameObject.SetActive(false);
            break;
            case 5:
                itemUI.GetChild(0).gameObject.SetActive(false);
                itemUI.GetChild(1).gameObject.SetActive(false);
                itemUI.GetChild(2).gameObject.SetActive(false);
                itemUI.GetChild(3).gameObject.SetActive(false);
                itemUI.GetChild(4).gameObject.SetActive(true);
            break;
        }
        /*
        switch(playerScript.playerHealth){
            case 0:
                healthBar.GetChild(3).gameObject.SetActive(false);
                healthBar.GetChild(4).gameObject.SetActive(false);
                healthBar.GetChild(5).gameObject.SetActive(false);
            break;
            case 1:
                healthBar.GetChild(3).gameObject.SetActive(true);
                healthBar.GetChild(4).gameObject.SetActive(false);
                healthBar.GetChild(5).gameObject.SetActive(false);
            break;
            case 2:
                healthBar.GetChild(3).gameObject.SetActive(true);
                healthBar.GetChild(4).gameObject.SetActive(true);
                healthBar.GetChild(5).gameObject.SetActive(false);
            break;
            case 3:
                healthBar.GetChild(3).gameObject.SetActive(true);
                healthBar.GetChild(4).gameObject.SetActive(true);
                healthBar.GetChild(5).gameObject.SetActive(true);
            break;
            default:
                healthBar.GetChild(3).gameObject.SetActive(true);
                healthBar.GetChild(4).gameObject.SetActive(true);
                healthBar.GetChild(5).gameObject.SetActive(true);
            break;
        }*/
        switch(playerScript.playerHealth){
            case 0:
                healthBar.GetChild(3).gameObject.SetActive(false);
                healthBar.GetChild(4).gameObject.SetActive(false);
                healthBar.GetChild(5).gameObject.SetActive(false);
                healthBar.GetChild(6).GetChild(0).gameObject.SetActive(false);
                healthBar.GetChild(7).GetChild(0).gameObject.SetActive(false);
                healthBar.GetChild(8).GetChild(0).gameObject.SetActive(false);
            break;
            case 1:
                healthBar.GetChild(3).gameObject.SetActive(true);
                healthBar.GetChild(4).gameObject.SetActive(false);
                healthBar.GetChild(5).gameObject.SetActive(false);
                healthBar.GetChild(6).GetChild(0).gameObject.SetActive(false);
                healthBar.GetChild(7).GetChild(0).gameObject.SetActive(false);
                healthBar.GetChild(8).GetChild(0).gameObject.SetActive(false);
            break;
            case 2:
                healthBar.GetChild(3).gameObject.SetActive(true);
                healthBar.GetChild(4).gameObject.SetActive(true);
                healthBar.GetChild(5).gameObject.SetActive(false);
                healthBar.GetChild(6).GetChild(0).gameObject.SetActive(false);
                healthBar.GetChild(7).GetChild(0).gameObject.SetActive(false);
                healthBar.GetChild(8).GetChild(0).gameObject.SetActive(false);
            break;
            case 3:
                healthBar.GetChild(3).gameObject.SetActive(true);
                healthBar.GetChild(4).gameObject.SetActive(true);
                healthBar.GetChild(5).gameObject.SetActive(true);
                healthBar.GetChild(6).GetChild(0).gameObject.SetActive(false);
                healthBar.GetChild(7).GetChild(0).gameObject.SetActive(false);
                healthBar.GetChild(8).GetChild(0).gameObject.SetActive(false);
            break;
            case 4:
                healthBar.GetChild(3).gameObject.SetActive(true);
                healthBar.GetChild(4).gameObject.SetActive(true);
                healthBar.GetChild(5).gameObject.SetActive(true);
                healthBar.GetChild(6).GetChild(0).gameObject.SetActive(true);
                healthBar.GetChild(7).GetChild(0).gameObject.SetActive(false);
                healthBar.GetChild(8).GetChild(0).gameObject.SetActive(false);
            break;
            case 5:
                healthBar.GetChild(3).gameObject.SetActive(true);
                healthBar.GetChild(4).gameObject.SetActive(true);
                healthBar.GetChild(5).gameObject.SetActive(true);
                healthBar.GetChild(6).GetChild(0).gameObject.SetActive(true);
                healthBar.GetChild(7).GetChild(0).gameObject.SetActive(true);
                healthBar.GetChild(8).GetChild(0).gameObject.SetActive(false);
            break;
            case 6:
                healthBar.GetChild(3).gameObject.SetActive(true);
                healthBar.GetChild(4).gameObject.SetActive(true);
                healthBar.GetChild(5).gameObject.SetActive(true);
                healthBar.GetChild(6).GetChild(0).gameObject.SetActive(true);
                healthBar.GetChild(7).GetChild(0).gameObject.SetActive(true);
                healthBar.GetChild(8).GetChild(0).gameObject.SetActive(true);
            break;
            default:
                healthBar.GetChild(3).gameObject.SetActive(false);
                healthBar.GetChild(4).gameObject.SetActive(false);
                healthBar.GetChild(5).gameObject.SetActive(false);
            break;
        }
        switch(playerScript.maxPlayerHealth){
            case 0: //mouse health dead
                healthBar.GetChild(0).gameObject.SetActive(false);
                healthBar.GetChild(1).gameObject.SetActive(false);
                healthBar.GetChild(2).gameObject.SetActive(true);
                healthBar.GetChild(3).gameObject.SetActive(false);
                healthBar.GetChild(4).gameObject.SetActive(false);
                healthBar.GetChild(5).gameObject.SetActive(false);

                healthBar.GetChild(6).gameObject.SetActive(false);
                healthBar.GetChild(7).gameObject.SetActive(false);
                healthBar.GetChild(8).gameObject.SetActive(false);
            break;
            case 1: //mouse health
                healthBar.GetChild(0).gameObject.SetActive(false);
                healthBar.GetChild(1).gameObject.SetActive(false);
                healthBar.GetChild(2).gameObject.SetActive(true);
                healthBar.GetChild(3).gameObject.SetActive(true);
                healthBar.GetChild(4).gameObject.SetActive(false);
                healthBar.GetChild(5).gameObject.SetActive(false);

                healthBar.GetChild(6).gameObject.SetActive(false);
                healthBar.GetChild(7).gameObject.SetActive(false);
                healthBar.GetChild(8).gameObject.SetActive(false);
            break;
            
            case 3:
                healthBar.GetChild(0).gameObject.SetActive(true);
                healthBar.GetChild(1).gameObject.SetActive(true);
                healthBar.GetChild(2).gameObject.SetActive(true);

                healthBar.GetChild(6).gameObject.SetActive(false);
                healthBar.GetChild(7).gameObject.SetActive(false);
                healthBar.GetChild(8).gameObject.SetActive(false);
            break;
            case 4:
                healthBar.GetChild(0).gameObject.SetActive(true);
                healthBar.GetChild(1).gameObject.SetActive(true);
                healthBar.GetChild(2).gameObject.SetActive(true);

                healthBar.GetChild(6).gameObject.SetActive(true);
                healthBar.GetChild(7).gameObject.SetActive(false);
                healthBar.GetChild(8).gameObject.SetActive(false);
                break;
            case 5:
                healthBar.GetChild(0).gameObject.SetActive(true);
                healthBar.GetChild(1).gameObject.SetActive(true);
                healthBar.GetChild(2).gameObject.SetActive(true);

                healthBar.GetChild(6).gameObject.SetActive(true);
                healthBar.GetChild(7).gameObject.SetActive(true);
                healthBar.GetChild(8).gameObject.SetActive(false);
                break;
            case 6:
                healthBar.GetChild(0).gameObject.SetActive(true);
                healthBar.GetChild(1).gameObject.SetActive(true);
                healthBar.GetChild(2).gameObject.SetActive(true);

                healthBar.GetChild(6).gameObject.SetActive(true);
                healthBar.GetChild(7).gameObject.SetActive(true);
                healthBar.GetChild(8).gameObject.SetActive(true);
                break;
            default:
                healthBar.GetChild(0).gameObject.SetActive(false);
                healthBar.GetChild(1).gameObject.SetActive(false);
                healthBar.GetChild(4).gameObject.SetActive(false);
                healthBar.GetChild(5).gameObject.SetActive(false);

                healthBar.GetChild(6).gameObject.SetActive(false);
                healthBar.GetChild(7).gameObject.SetActive(false);
                healthBar.GetChild(8).gameObject.SetActive(false);
            break;
        }

        if (playerScript.keyItems.Contains(42))
        {
            keys.GetChild(0).gameObject.SetActive(true);
        }
        else
        {
            keys.GetChild(0).gameObject.SetActive(false);
        }
        if (playerScript.keyItems.Contains(41))
        {
            keys.GetChild(1).gameObject.SetActive(true);
        }
        else
        {
            keys.GetChild(1).gameObject.SetActive(false);
        }
        if (playerScript.keyItems.Contains(43))
        {
            keys.GetChild(2).gameObject.SetActive(true);
        }
        else
        {
            keys.GetChild(2).gameObject.SetActive(false);
        }
        if (playerScript.keyItems.Contains(44))
        {
            keys.GetChild(3).gameObject.SetActive(true);
        }
        else
        {
            keys.GetChild(3).gameObject.SetActive(false);
        }
        if (playerScript.keyItems.Contains(45))
        {
            keys.GetChild(4).gameObject.SetActive(true);
        }
        else
        {
            keys.GetChild(4).gameObject.SetActive(false);
        }
    }
}
