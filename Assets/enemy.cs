using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemy : MonoBehaviour
{
    public playerMovement playerScript;
    public GameObject player;
    public bool enemyHit = false;
    public bool justHit = true;
    public int enemyHealth = 3;
    public Color hitColor;
    private ParticleSystem particle;

    // Start is called before the first frame update
    void Start()
    {
        //playerScript = player.GetComponent<playerMovement>();
        particle = GetComponent<ParticleSystem>();
    }

    // Update is called once per frame
    void Update()
    {
        IframeCheck();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player" && !playerScript.playerHit){
            player = other.gameObject;
            playerScript = player.GetComponent<playerMovement>();

            playerScript.screenFX.material.SetColor("_Color", new Color(0f, 0f, 0f, 0.0f));
            playerScript.screenFX.material.SetColor("_EmissionColor", new Color(1f, 0.1650943f, 0.1650943f, 0.0f));

            playerScript.playerHealth -= 1;
            playerScript.playerHit = true;
        }
        if(other.tag == "attack" && !enemyHit){
            enemyHealth -= 1;
            enemyHit = true;
            var main = particle.main;
            main.startColor = hitColor;
            
            //GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 0f, 0f, 1.0f));
        }
    }

    void IframeCheck()
    {
        if(enemyHealth <= 0){
            Destroy(gameObject);
        }
        if (enemyHit && justHit)
        {
            Invoke("colRefresh", 1);
            justHit = false;
        }
    }

    void colRefresh()
    {
        enemyHit = false; 
        justHit = true;
        var main = particle.main;
        main.startColor = new Color(1f, 1f, 1f, 1.0f);
        //GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1.0f));
    }

}
