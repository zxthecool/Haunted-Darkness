using System.Dynamic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class enemy : MonoBehaviour
{
    public playerMovement playerScript;
    public GameObject player;

    public AudioSource enemyAudioSource;
    public AudioClip enemyHitSound;
    public AudioClip enemyDeathSound;
    private bool audioCooldown;
    private bool deathCooldown;

    public int damageAmount = 1;
    public int enemyHealth = 3;

    public bool enemyHit = false;
    public bool justHit = true;
    public Color hitColor;

    private ParticleSystem particle;

    void Start()
    {
        particle = GetComponent<ParticleSystem>();
        if (enemyAudioSource == null)
        {
            enemyAudioSource = GetComponent<AudioSource>();
            enemyAudioSource.volume = .5f;
        }
    }

    void Update()
    {
        IframeCheck();
        if (!audioCooldown && enemyAudioSource != null)
        {
            Invoke("playAudio",5 - Random.Range(.01f, 4));
            audioCooldown = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // damages the player when the enemy touches them
        if (other.CompareTag("Player"))
        {
            player = other.gameObject;
            playerScript = player.GetComponent<playerMovement>();

            if (playerScript != null && !playerScript.playerHit)
            {
                playerScript.screenFX.material.SetColor(
                    "_Color",
                    new Color(0f, 0f, 0f, 0f)
                );

                playerScript.screenFX.material.SetColor(
                    "_EmissionColor",
                    new Color(1f, 0.165f, 0.165f, 0f)
                );

                playerScript.playerHealth -= damageAmount;
                if (playerScript.playerHealth > 0)
                {
                    playerScript.PlayDamageSound();
                }

                playerScript.playerHit = true;
            }
        }

        // damages the enemy when the sword touches it
        if (other.tag == "attack" && !enemyHit)
        {
            enemyHealth -= 1;
            enemyHit = true;

            if(enemyAudioSource !=null && enemyHitSound != null)
            {
                enemyAudioSource.PlayOneShot(enemyHitSound, .5f);
            }

            if (particle != null)
            {
                var main = particle.main;
                main.startColor = hitColor;
            }
        }
        if (other.CompareTag("Explode") && !enemyHit)
        {
            enemyHealth -= 3;
            enemyHit = true;

            if(enemyAudioSource !=null && enemyHitSound != null)
            {
                enemyAudioSource.PlayOneShot(enemyHitSound, .5f);
            }

            if (particle != null)
            {
                var main = particle.main;
                main.startColor = hitColor;
            }
        }
    }

    void IframeCheck()
    {
        if (enemyHealth <= 0 && !deathCooldown)
        {
            if(enemyAudioSource != null && enemyDeathSound != null){
                enemyAudioSource.PlayOneShot(enemyDeathSound, .5f);
            }
            GetComponent<Collider>().enabled = false;
            deathCooldown = true;
            Invoke("death", .8f);
        }

        if (enemyHit && justHit)
        {
            Invoke("colRefresh", .6f);
            justHit = false;
        }
    }

    void death()
    {
        Destroy(gameObject);
    }

    void colRefresh()
    {
        enemyHit = false;
        justHit = true;

        if (particle != null)
        {
            var main = particle.main;
            main.startColor = Color.white;
        }
    }

    void playAudio()
    {
        enemyAudioSource.Play();
        Invoke("audioRefresh", 2);
    }

    void audioRefresh()
    {
        audioCooldown = false;
    }
}