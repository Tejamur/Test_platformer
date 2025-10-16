using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Player : MonoBehaviour
{
    // Private kintamieji
    private Rigidbody2D rb;
    private bool grounded = false;
    private int CarrotCount = 0;

    //Public kintamieji
    //--- judejimas---
    public float jumpForce = 5;
    public float movementSpeed = 4;
    
    public GameObject spawner;

    //--zaidimo pradzia ir pabaiga--
    public static event System.Action OnDeath;// static - yra globalus, priklauso paciai klasei, event - ivykis, kuriam ivykus suveikia kiti susieti scriptai, System.Action - ivykio tipas(be parametru ir grazinimo reiksmes)
    public static bool GameStarted = false;
    public GameObject startMessageUI;
    public EndScore endScore;
    public TextMeshProUGUI scoreText;
    //--audio---
    public AudioSource audioSource; //audiosource trumpiem garsam (pasokimui ir taskam)
   public AudioSource walkAudioSource; //audiosource loopinanciam garsui (vaiksciojimui)
    public AudioClip jumpSound;
    public AudioClip pointSound;
    public AudioClip walkSound;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
       
        spawner.SetActive(false); // kol zaidimas neprasidejo, nessispawnina naujos platformos
        startMessageUI.SetActive(true); // rodomas tekstas, kaip pradeti zaidima
    }

    void Update()
    {
        if (!GameStarted)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                GameStarted = true;
                spawner.SetActive(true);
                startMessageUI.SetActive(false);
            }

            return; // jei nepradedamas zaidimas, tolimesnis kodas neveikia
        }

        if (Input.GetKeyDown(KeyCode.Space) && grounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            audioSource.PlayOneShot(jumpSound);
        }

        //Vaiksciojimas
        float horizontal = Input.GetAxisRaw("Horizontal"); //-1 jei i kaire, 1 jei i desine
        Vector2 direction = new Vector2(horizontal, 0f);
        rb.velocity = new Vector2(direction.x * movementSpeed, rb.velocity.y); // x = -1 arba 1 kart greitis (nurodo judejima,greiti x asyje), rb.velocity.y palieka toki pati greiti judejimui aukstyn zemyn, kad nesustabdytu pasokimu ar kritimu
        
        if (grounded && horizontal > 0 || horizontal<0 ) // jeigu ant platformos ir juda
        {
            if (!walkAudioSource.isPlaying)
            {
                walkAudioSource.clip = walkSound;
                walkAudioSource.loop = true;
                walkAudioSource.Play();
            }
        }
        else
        {
            if (walkAudioSource.isPlaying)
            {
                walkAudioSource.Stop(); 
            }
        }

    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground")) //tikrina ar ant platformos
        {
            grounded = true;
        }

        if (collision.gameObject.CompareTag("Spikes")) //tikrina ar paliete spyglius
        {
            spawner.SetActive(false); //isjungiam spawneri,kad nebebutu nauju platformu
            Destroy(this);
            OnDeath?.Invoke();// ? - tikrina, ar yra susietu scriptu, kad isvengtu erroru, Invoke() iskviecia susietus scriptus, funkcijas (naudoju sustabdyti Grounds judejima);
            endScore.ShowScore(CarrotCount);

            
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground")) //kai nebe ant platformos
        {
            grounded = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Carrot")) //paprasta morka
        {
            CarrotCount++;
            scoreText.text = CarrotCount.ToString();
            Destroy(collision.gameObject); //panaikina morka su kuria collidinom
            audioSource.PlayOneShot(pointSound);
        }
        else if (collision.CompareTag("CarrotGold")) //auksine morka
        {
            CarrotCount += 2;
            scoreText.text = CarrotCount.ToString();
            Destroy(collision.gameObject); //panaikina morka su kuria collidinom
            audioSource.PlayOneShot(pointSound);
        }
    }
}