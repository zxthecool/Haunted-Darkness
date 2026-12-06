using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lockedDoor : MonoBehaviour
{
    public int doorID;
    public bool open = false;
    public bool openAnim = false;
    public bool contact = false;
    private GameObject player;
    private playerMovement playerScript;
    private Animator animator;


    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void OnTriggerStay(Collider other)
    {
        if (other.tag == "Player")
        {
            player = other.gameObject;
            playerScript = player.GetComponent<playerMovement>();
            contact = true;
            if (playerScript.keyItems.Contains(doorID) && Input.GetButton("Use Item") && open == false || playerScript.keyItems.Contains(doorID) && Input.GetButton("Attack") && open == false)
            {
                open = true;
                openAnim = true;
                animator.Play("Open");
                //playerScript.inventory.Remove(doorID);
            }
        }
        else
        {
            contact = false;
        }
    }
}
