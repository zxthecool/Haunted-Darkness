using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Animations;
using System.Runtime.CompilerServices;
//using System.Diagnostics;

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
    private Vector3 CamRotation;
    private bool isDying = false;

    public int maxPlayerHealth;
    public int playerHealth = 3;
    public GameScreenManager screenManager;
    public float playerStamina = 10;
    public bool playerHit = false;
    public bool justHit = true;
    public int heldItem = 0;
    public List<int> inventory = new List<int>{};
    public List<int> keyItems = new List<int>{};
    public bool attackRefresh;
    public int weapon = 0;
    private float prevScroll;
    private float fadeIn;

    private bool sinking;
    public Renderer screenFX;
    private float deathAnim;

    private Animator animator;

    private GameObject grappleObject;
    private RaycastHit hit;
    private bool animGrapple = false;

    public bool mouse;
    private Vector3 playerScale;
    public int storedPlayerHealth;
    public int storedPlayerMaxHealth;
    private bool mouseCooldown;
    public bool mouseArea;



    public GameObject bombObject;

    private Vector3 currentPos;

    public Vector3 startPos;


    [Header("Sound Effects")]
    public AudioSource sfxSource;
    public AudioClip footstepSound;
    public AudioClip jumpSound;
    public AudioClip swordSwipeSound;
    public AudioClip itemPickupSound;
    public AudioClip damageSound;
    public AudioClip deathSound;
    public AudioClip healthPickupSound;
    public AudioClip extraHealthPickupSound;
    public AudioClip hookShotSound;
    public AudioClip mouseSound;
    public AudioClip mouseHoleSound;
    public float footstepInterval = 0.45f;
    private float footstepTimer;

    // Start is called before the first frame update
    void Start()
    {
        conn = GetComponent<CharacterController>();
        mainCam = Camera.main;
        
        if(sfxSource == null)
        {
            sfxSource = GetComponent<AudioSource>();
        }
        prevScroll = Input.mouseScrollDelta.y;
        startPos = transform.position;
        CamRotation = Vector3.zero;
        screenFX = transform.GetChild(2).GetComponent<Renderer>();
        fadeIn = 0.0f;
        deathAnim = 1.5f;
        grappleObject = transform.GetChild(3).gameObject;
        animator = GetComponent<Animator>();
        playerScale = transform.localScale;
    }

    // Update is called once per frame
    void Update()
    {
        GrappleAnim();
        if(conn.enabled){
            Movement();
            mouseLook();
            IframeCheck();
            itemChange();
            mouseAreaCheck();
            itemUseCheck();
            Attack();
            HandleFootsteps();
        }
        else if (sinking){
            fadeIn = Mathf.Lerp(fadeIn, 1.0f, Time.deltaTime * 2.0f);
            screenFX.material.SetColor("_Color", new Color(0f, 0f, 0f, fadeIn));
            //material.SetColor("_EmissionColor", new Color(1f, 0.1650943, 0.1650943, fadeIn));
            transform.position = Vector3.Lerp(transform.position, new Vector3(currentPos.x,currentPos.y - deathAnim,currentPos.z), Time.deltaTime);
            Vector3 targetRotation = new Vector3(-75,0,0);
            mainCam.transform.localRotation = Quaternion.Lerp(mainCam.transform.localRotation, Quaternion.Euler(targetRotation.x, targetRotation.y, targetRotation.z), Time.deltaTime);
            //mainCam.transform.rotation = Quaternion.Lerp(mainCam.transform.rotation, Quaternion.Euler(-75, Quaternion.Euler(mainCam.transform.rotation).y, Quaternion.Euler(mainCam.transform.rotation).z, Time.deltaTime));
        }
    }

    private void GrappleAnim()
    {
        if(animGrapple){
            if (hit.collider != null && hit.collider.tag == "grapplePoint" && grappleObject.activeSelf == true)
            {
                conn.enabled = false;
                transform.position = Vector3.Lerp(transform.position, hit.point, Time.deltaTime * 4.0f);
                if(Vector3.Distance(transform.position, hit.point) < .3f)
                {
                    animGrapple = false;
                    conn.enabled = true;
                }
            }
        }
        //else{conn.enabled = true;}
    }

    void itemUseCheck(){
        if(heldItem == 2){ //logic for grapple hook indicator
            //Vector3 mousePos = Input.mousePosition;
            //Ray ray = mainCam.ScreenPointToRay(Input.mousePosition);

            //hit.collider.tag == "sometag";
            //grappleObject.transform.position - transform.position
            Physics.Raycast(transform.position, transform.forward, out hit, 10.0f);

            
            if (hit.collider != null && hit.collider.tag == "grapplePoint")
            {
                grappleObject.SetActive(true);
                //Vector3 localPos = transform.InverseTransformPoint(hit.point.x, hit.point.y, hit.point.z);
                //localPos.z -= .5f;
                grappleObject.transform.position = hit.point;     
            }
            else
            {
                grappleObject.SetActive(false);
            }
        }
        else{grappleObject.SetActive(false);}

        if(Input.GetButtonDown("Use Item")){
            switch (heldItem)
            {
                case 0: //Empty hand, does nothing
                break;

                case 1: //jump feather, handled in Movement()
                
                break;

                case 2: //Grappling hook
                //detect if ray has hit the plane
                //if (plane.Raycast(ray, out hit, 100.0f)){
                    //move target to clicked point on plane
                //    targetTransform.position = new Vector3(hit.point.x, hit.point.y + .5f, hit.point.z);
                //} 
                if (hit.collider != null && hit.collider.tag == "grapplePoint"){
                    animGrapple = true;
                    PlayHookShotSound();
                }
                break;

                case 3: //Apple
                if(playerHealth < maxPlayerHealth){
                    PlayHealthPickupSound();
                    playerHealth += 1;
                    inventory.Remove(3);
                    if(inventory.Count != 0){
                        heldItem = inventory[0];
                    }
                    else{
                        heldItem = 0;
                    }
                }
                break;

                case 4: //Mouse Amulet
                    if(!mouse && !mouseCooldown){
                        PlayMouseSound();
                        storedPlayerHealth = playerHealth;
                        storedPlayerMaxHealth = maxPlayerHealth;
                        mouse = true;
                        conn.stepOffset = .001f;
                        float mouseScale = .05f;
                        transform.localScale = new UnityEngine.Vector3(mouseScale, mouseScale, mouseScale);
                        playerHealth = 1;
                        maxPlayerHealth = 1;
                        mouseCooldown = true;
                        Invoke("mouseRefresh", 3);
                    }
                    else if(!mouseCooldown && !mouseArea)
                    {
                        PlayMouseSound();
                        playerHealth = storedPlayerHealth;
                        maxPlayerHealth = storedPlayerMaxHealth;
                        transform.localScale = playerScale;
                        mouse = false;
                        mouseCooldown = true;
                        conn.stepOffset = .03f;
                        Invoke("mouseRefresh", 3);
                    }
                break;

                case 5: //bomb
                if(bombObject != null){
                    var bombScript = bombObject.GetComponent<placedBomb>();
                    if(bombScript.placed == false){
                        bombObject.SetActive(true);
                        bombScript.placed = true;
                        //bombObject.GetComponent<PositionConstraint>().constraintActive = false;
                    }
                }

                break;

                default:
                break;
            }
        }
    }
    void mouseRefresh()
    {
        mouseCooldown = false;
    }

    void mouseAreaCheck()
    {
        if (mouseArea)
        {
            speed = .5f;
        }
        else
        {
            speed = 6;
        }
    }

    void itemChange(){
        if(Input.mouseScrollDelta.y != 0 && heldItem != 0 && !mouse || Input.GetAxis("Change Item") != 0 && Input.GetButtonDown("Change Item") && heldItem != 0 && !mouse){    //Input.GetAxis("Change Item") != prevScroll
            int itemInd = inventory.IndexOf(heldItem);
            int change = Math.Sign(Input.mouseScrollDelta.y);

            /*
            //check if there is another of the same held item
            List<int> flippedList = new List<int>{};
            inventory.CopyTo(flippedList);
            flippedList.Remove(itemInd);
            if(flippedList.IndexOf(heldItem) != -1)
            {
                if(itemInd == inventory.Count - 1 && change == 1){
                    heldItem = inventory[0];
                }
                else if(itemInd == 0 && change == -1){
                    heldItem = inventory[inventory.Count - 1];
                }
                else{
                    heldItem = inventory[itemInd + change];
                }

                return null;
            }*/

            if(Input.GetAxis("Change Item") != 0 && Input.GetButtonDown("Change Item"))
            {
                change = Math.Sign(Input.GetAxis("Change Item"));
                //Debug.Log(change);
            }

            //print(change);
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
        else if (mouse)
        {
            heldItem = 4;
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

        float rightStickDelta = Input.GetAxisRaw("Right Stick Horizontal");

        transform.Rotate(0,rightStickDelta,0);
    }

    void Attack(){
        if(Input.GetButtonDown("Attack") && !attackRefresh && weapon != 0 || Input.GetAxisRaw("Attack") > 0 && !attackRefresh && weapon != 0){
            animator.Play("Attack");
            attackRefresh = true;
            transform.GetChild(1).gameObject.SetActive(true);
            PlaySwordSound();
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
        
        //if (Input.GetButtonDown("Jump") && inventory.Contains(1))
        //{
        //    yspeed = -0.5f;
        //}

        Vector3 vel = moveDirection * magnitude;
        vel.y = yspeed;
        //transform.Translate(vel * Time.deltaTime);
        conn.Move(vel * Time.deltaTime);

        if (conn.isGrounded)
        {
            yspeed = -0.5f;
            isGrounded = true;
            if (Input.GetButtonDown("Jump") && inventory.Contains(1))
            {
                yspeed = jumpSpeed;
                isGrounded = false;
                PlayJumpSound();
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
            deathAnim = .4f;
            deathRespawn();
        }
        if (playerHit && justHit)
        {
            screenFX.gameObject.SetActive(true);
            Invoke("colRefresh", 1);
            justHit = false;
            //Invoke("flash", .5f);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        //if(other.tag == "deathPlane" && playerHealth == 0)death();
        if(other.tag == "deathPlane"){
            deathAnim = 1.5f;
            deathRespawn();
        }
        if(other.tag == "grapplePoint")
        {
            animGrapple = false;
            conn.enabled = true;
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

    void deathRespawn(){
        //GetComponent<playerMovement>().enabled = false;
        //GetComponent<MeshRenderer>().enabled = false;
        if(isDying)
        return;

        isDying = true;
        PlayDeathSound();
        
        currentPos = transform.position;
        conn.enabled = false;
        sinking = true;
        screenFX.gameObject.SetActive(true);
        screenFX.material.SetColor("_EmissionColor", new Color(0f, 0f, 0f, 0.0f));

        if (playerHealth <= 0)
        {
            playerHealth = 0;
            Invoke("OpenLoseScreen", 2f);
        }
        else
        {
            Invoke("deathRespawn2", 2f);
        }
    }

    void OpenLoseScreen()
    {
        if (screenManager != null)
        {
        screenManager.ShowLoseScreen();
        }
    }
    

    void deathRespawn2(){
        sinking = false;
        transform.position = startPos;
        conn.enabled = true;
        screenFX.gameObject.SetActive(false);

        GetComponent<MeshRenderer>().enabled = true;
        GetComponent<playerMovement>().enabled = true;
        mainCam.transform.localRotation = Quaternion.Euler(CamRotation);
        fadeIn = 0.0f;
        isDying = false;
    }

    void colRefresh()
    {
        playerHit = false; 
        justHit = true;
        GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1.0f));
        
        if(playerHealth != 0){
            screenFX.gameObject.SetActive(false);
        }
    }


    public void PlayPickupSound()
{
    if (sfxSource != null && itemPickupSound != null)
    {
        sfxSource.PlayOneShot(itemPickupSound);
    }
}

void PlayJumpSound()
{
    if (sfxSource != null && jumpSound != null)
    {
        sfxSource.PlayOneShot(jumpSound);
    }
}

void PlaySwordSound()
{
    if (sfxSource != null && swordSwipeSound != null)
    {
        sfxSource.PlayOneShot(swordSwipeSound);
    }
}

public void PlayDamageSound()
{
    if (sfxSource != null && damageSound != null)
    {
        sfxSource.PlayOneShot(damageSound);
    }
}

public void PlayDeathSound()
{
    if (sfxSource != null && deathSound != null)
    {
        sfxSource.PlayOneShot(deathSound);
    }
}
public void PlayHealthPickupSound()
    {
        if (sfxSource != null && healthPickupSound != null)
        {
            sfxSource.PlayOneShot(healthPickupSound);
        }
    }

public void PlayExtraHealthPickupSound()
    {
        if (sfxSource != null && extraHealthPickupSound != null)
        {
            sfxSource.PlayOneShot(extraHealthPickupSound, .25f);
        }
    }

public void PlayHookShotSound()
    {
        if (sfxSource != null && hookShotSound != null)
        {
            sfxSource.PlayOneShot(hookShotSound, .5f);
        }
    }

    public void PlayMouseSound()
    {
        if (sfxSource != null && mouseSound != null)
        {
            sfxSource.PlayOneShot(mouseSound, .25f);
        }
    }
    public void PlayMouseHoleSound()
    {
        if (sfxSource != null && mouseHoleSound != null)
        {
            sfxSource.PlayOneShot(mouseHoleSound);
        }
    }
    

void HandleFootsteps()
{
    Vector3 horizontalVelocity = new Vector3(
        conn.velocity.x,
        0,
        conn.velocity.z
    );

    bool isWalking = conn.isGrounded && horizontalVelocity.magnitude > 0.1f;

    if (isWalking)
    {
        footstepTimer = Mathf.Lerp(footstepTimer, -.1f, Time.deltaTime * 3.0f);
        //footstepTimer -= Time.deltaTime;

        if (footstepTimer <= 0f)
        {
            if (sfxSource != null && footstepSound != null)
            {
                sfxSource.PlayOneShot(footstepSound);
            }

            footstepTimer = footstepInterval;
         }
        }
    else
        {
        //footstepTimer = 0f;
        }
    }
}
