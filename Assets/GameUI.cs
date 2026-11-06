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

    // Start is called before the first frame update
    void Start()
    {
        playerScript = player.GetComponent<playerMovement>();
        weaponUI = transform.GetChild(0);
        itemUI = transform.GetChild(1);
        healthBar = transform.GetChild(2);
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
            break;
            case 1:
                itemUI.GetChild(0).gameObject.SetActive(true);
                itemUI.GetChild(1).gameObject.SetActive(false);
                itemUI.GetChild(2).gameObject.SetActive(false);
            break;
            case 2:
                itemUI.GetChild(0).gameObject.SetActive(false);
                itemUI.GetChild(1).gameObject.SetActive(true);
                itemUI.GetChild(2).gameObject.SetActive(false);
            break;
            case 3:
                itemUI.GetChild(0).gameObject.SetActive(false);
                itemUI.GetChild(1).gameObject.SetActive(false);
                itemUI.GetChild(2).gameObject.SetActive(true);
            break;
        }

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
                healthBar.GetChild(3).gameObject.SetActive(false);
                healthBar.GetChild(4).gameObject.SetActive(false);
                healthBar.GetChild(5).gameObject.SetActive(false);
            break;
        }
    }
}
