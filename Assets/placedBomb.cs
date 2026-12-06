using System.Collections;
using UnityEngine;
using UnityEngine.Animations;
public class placedBomb : MonoBehaviour
{
    private ParticleSystem bombParticle;
    private GameObject explodeObject;
    private playerMovement playerScript;
    public GameObject player;
    public float scaleExplode1;
    public float scaleExplode2;
    public float scaleExplode3;
    private Rigidbody RB;

    private float scaleLerp;

    //private Emission emi;
    public int explodeStage;
    
    public bool placed;
    public bool placed1;

    // Start is called before the first frame update
    void Start()
    {
        //GetComponent<PositionConstraint>().constraintActive = true;
        bombParticle = GetComponent<ParticleSystem>();
        explodeObject = transform.GetChild(0).gameObject;
        var emi = bombParticle.emission;
        RB = GetComponent<Rigidbody>();
    }

    void Update()
    {   
        if(placed && !placed1){
            placed1 = true;
            Invoke("bombPlaced", .5f);
        }
        switch (explodeStage)
        {
            case 0:

            break;
            case 1:
                RB.velocity = new Vector3(0,0,0);
                scaleLerp = Mathf.Lerp(explodeObject.transform.localScale.x, scaleExplode1, Time.deltaTime * 4.0f);
                explodeObject.transform.localScale = new UnityEngine.Vector3(scaleLerp, scaleLerp, scaleLerp);
            break;
            case 2:
                RB.velocity = new Vector3(0,0,0);
                scaleLerp = Mathf.Lerp(explodeObject.transform.localScale.x, scaleExplode2, Time.deltaTime * 8.0f);
                explodeObject.transform.localScale = new UnityEngine.Vector3(scaleLerp, scaleLerp, scaleLerp);
            break;
            case 3:
                RB.velocity = new Vector3(0,0,0);
                //scaleLerp = Mathf.Lerp(transform.localScale, scaleExplode3, Time.deltaTime * 2.0f);
                //transform.localScale = new UnityEngine.Vector3(scaleLerp, scaleLerp, scaleLerp);
            break;
            default:
            break;
        }
    }

    void OnEnable()
    {
        //GetComponent<PositionConstraint>().constraintActive = true;
        bombParticle = GetComponent<ParticleSystem>();
        explodeObject = transform.GetChild(0).gameObject;
        var emi = bombParticle.emission;
        transform.position = player.transform.position + player.transform.forward;
        

        explodeObject.SetActive(false);
        if(placed && !placed1){
            placed1 = true;
            Invoke("bombPlaced", .5f);
        }
    }

    void bombPlaced()
    {
        var emi = bombParticle.emission;
        emi.enabled = true;
        //GetComponent<PositionConstraint>().constraintActive = false;
        //transform.position = player.transform.position;
        Invoke("Explode", 3);
    }

    void Explode()
    {
        //GetComponent<PositionConstraint>().constraintActive = false;
        RB.velocity = new Vector3(0,0,0);

        gameObject.GetComponent<Collider>().enabled = false;
        explodeObject.transform.localScale = new UnityEngine.Vector3(0, 0, 0);
        explodeStage = 1;
        var emi = bombParticle.emission;
        emi.enabled = false;
        explodeObject.SetActive(true);
        Invoke("Explode2", 1);
    }

    void Explode2()
    {
        explodeStage = 2;
        Invoke("ExplodeHitboxOff", .25f);
        Invoke("Explode3", 1);
    }
    void Explode3()
    {
        explodeStage = 3;
        Invoke("BombRefresh", .1f);
    }

    void ExplodeHitboxOff()
    {
        explodeObject.GetComponent<Collider>().enabled = false;
    }

    void BombRefresh()
    {
        
        explodeObject.SetActive(false);
        //GetComponent<PositionConstraint>().constraintActive = true;
        var emi = bombParticle.emission;
        emi.enabled = true;
        placed = false;
        placed1 = false;
        explodeObject.GetComponent<Collider>().enabled = true;
        gameObject.GetComponent<Collider>().enabled = true;
        gameObject.SetActive(false);
    }


    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player"){
            player = other.gameObject;
            playerScript = player.GetComponent<playerMovement>();
            if(!playerScript.playerHit){
                playerScript.screenFX.material.SetColor("_Color", new Color(0f, 0f, 0f, 0.0f));
                playerScript.screenFX.material.SetColor("_EmissionColor", new Color(1f, 0.1650943f, 0.1650943f, 0.0f));

                playerScript.playerHealth -= 1;
                playerScript.playerHit = true;
            }
        }
    }

}
