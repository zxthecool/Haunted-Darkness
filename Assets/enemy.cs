using UnityEngine;

public class enemy : MonoBehaviour
{
    public playerMovement playerScript;
    public GameObject player;

    public AudioSource enemyAudioSource;
    public AudioClip enemyHitSound;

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
        }
    }

    void Update()
    {
        IframeCheck();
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
        if (other.CompareTag("attack") && !enemyHit)
        {
            enemyHealth -= 1;
            enemyHit = true;

            if(enemyAudioSource !=null && enemyHitSound != null)
            {
                enemyAudioSource.PlayOneShot(enemyHitSound);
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
        if (enemyHealth <= 0)
        {
            Destroy(gameObject);
        }

        if (enemyHit && justHit)
        {
            Invoke("colRefresh", 1f);
            justHit = false;
        }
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
}