using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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

    [Header("Sound Effects")]
    public AudioSource sfxSource;
    public AudioClip footstepSound;
    public AudioClip jumpSound;
    public AudioClip swordSwipeSound;
    public AudioClip itemPickupSound;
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
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
        mouseLook();
        IframeCheck();
        Attack();
        HandleFootsteps();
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
    if (Input.GetButtonDown("Fire1") && !attackRefresh && weapon != 0){
        Debug.Log("Sword attack detected");

        attackRefresh = true;
        transform.GetChild(1).gameObject.SetActive(true);

        if (sfxSource != null && swordSwipeSound != null)
        {
            sfxSource.PlayOneShot(swordSwipeSound, 1f);
            Debug.Log("Sword sound played");
        }
        else
        {
            Debug.LogWarning("Sword Audio Source or clip is missing");
        }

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
        
        if (Input.GetButtonDown("Jump"))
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
            if (Input.GetButtonDown("Jump"))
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
            Destroy(gameObject);
        }
        if (playerHit && justHit)
        {
            transform.GetChild(2).gameObject.SetActive(true);
            Invoke("colRefresh", 1);
            justHit = false;
            //Invoke("flash", .5f);
        }
    }

    void colRefresh()
    {
        playerHit = false; 
        justHit = true;
        GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1.0f));
        transform.GetChild(2).gameObject.SetActive(false);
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
        footstepTimer -= Time.deltaTime;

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
        footstepTimer = 0f;
        }
    }
}