using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class playerMovement : MonoBehaviour
{
    public float speed;
    public float rotationSpeed;
    public float jumpSpeed;
    private float yspeed;
    private CharacterController conn;
    public bool isGrounded;
    public bool doubleJump;
    private Camera mainCam;

    public int playerHealth = 3;
    public float playerStamina = 10;
    public bool playerHit = false;
    public bool justHit = true;
    public int heldItem = 0;
    public List<int> inventory = new List<int>{};
    public bool attackRefresh;
    public int weapon = 0;
    private float prevScroll;

    public Vector3 startPos;


    // Start is called before the first frame update
    void Start()
    {
        conn = GetComponent<CharacterController>();
        mainCam = Camera.main;
        prevScroll = Input.mouseScrollDelta.y;
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
        mouseLook();
        IframeCheck();
        itemChange();
        Attack();
    }

    void itemChange(){
        if(Input.mouseScrollDelta.y != 0 && heldItem != 0){    //Input.GetAxis("Change Item") != prevScroll
            int itemInd = inventory.IndexOf(heldItem);
            int change = Math.Sign(Input.mouseScrollDelta.y);
            print(change);
            if(itemInd == inventory.Count - 1 && change == 1){
                heldItem = inventory[0];
            }
            else if(itemInd == 0 && change == -1){
                heldItem = inventory[inventory.Count - 1];
            }
            else{
                heldItem = inventory[itemInd + change];
            }
            prevScroll = Input.GetAxis("Change Item");
        }
         //Input.mouseScrollDelta.y
    }

    void mouseLook(){
        Cursor.lockState = CursorLockMode.Locked;
        //if (Cursor.lockState != CursorLockMode.Locked) return;

        Vector2 targetMouseDelta = new Vector2(
            Input.GetAxisRaw("Mouse X"),
            Input.GetAxisRaw("Mouse Y")
        );

        transform.Rotate(0,targetMouseDelta.x,0);
    }

    void Attack(){
        if(Input.GetButtonDown("Fire1") && !attackRefresh && weapon != 0){
            attackRefresh = true;
            transform.GetChild(1).gameObject.SetActive(true);
            Invoke("atkRefresh", .5f);
        }
    }

    void atkRefresh(){
        attackRefresh = false;
        transform.GetChild(1).gameObject.SetActive(false);
    }

    void Movement(){
        //Made by following Kozmobot Games' Unity 3D platformer tutorials
        float hMove = Input.GetAxis("Horizontal");
        float vMove = Input.GetAxis("Vertical");

        Vector3 moveDirection = new Vector3(hMove, 0 , vMove);
        //moveDirection.Normalize();
        float magnitude = moveDirection.magnitude;
        magnitude = Mathf.Clamp01(magnitude);
        //transform.Translate(moveDirection * speed * Time.deltaTime, Space.World);

        var matrix = Matrix4x4.Rotate(Quaternion.Euler(0,transform.eulerAngles.y,0));
        var skewedInput = matrix.MultiplyPoint3x4(moveDirection);

        //moveDirection.Normalize();
        moveDirection = Vector3.ClampMagnitude(skewedInput, 1f);

        conn.SimpleMove(moveDirection * magnitude * speed);

        yspeed += Physics.gravity.y * Time.deltaTime;
        
        if (Input.GetButtonDown("Jump") && heldItem == 1)
        {
            yspeed = -0.5f;
        }

        Vector3 vel = moveDirection * magnitude;
        vel.y = yspeed;
        //transform.Translate(vel * Time.deltaTime);
        conn.Move(vel * Time.deltaTime);

        if (conn.isGrounded)
        {
            yspeed = -0.5f;
            isGrounded = true;
            if (Input.GetButtonDown("Jump") && heldItem == 1)
            {
                yspeed = jumpSpeed;
                isGrounded = false;
            }
        }

        if(moveDirection != Vector3.zero)
        {
            Quaternion toRotate = Quaternion.LookRotation(moveDirection, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotate, rotationSpeed * Time.deltaTime);
        }
    }

    void IframeCheck()
    {
        if(playerHealth <= 0){
            death();
        }
        if (playerHit && justHit)
        {
            transform.GetChild(2).gameObject.SetActive(true);
            Invoke("colRefresh", 1);
            justHit = false;
            //Invoke("flash", .5f);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.tag == "deathPlane" && playerHealth == 0)
        {
            death();
        }
        else if(other.tag == "deathPlane"){

        }
    }

    void death()
    {
        //playerHealth = 0;
        //GetComponents<AudioSource>()[6].Play();
        GetComponent<playerMovement>().enabled = false;
        GetComponent<MeshRenderer>().enabled = false;
        Invoke("death2",1);
    }

    void death2()
    {
        GetComponent<MeshRenderer>().enabled = true;
        transform.position = startPos;
        //playerHealth = 6;
        GetComponent<playerMovement>().enabled = true;
    }

    void colRefresh()
    {
        playerHit = false; 
        justHit = true;
        GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1.0f));
        transform.GetChild(2).gameObject.SetActive(false);
    }
}