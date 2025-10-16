using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grounds : MonoBehaviour
{
    //public kintamieji
    public float speed = 3;

    public float xOffset = 1;
    public float yOffset = 1;

    public List<GameObject> carrots;
    public Player player;
   

    void Start()
    {

        Vector3 offset = new();
        offset.x += Random.Range(-xOffset, xOffset);
        offset.y += Random.Range(-yOffset, yOffset);

        transform.position += offset; //pakeicia siek tiek platformos vieta

        int rnd = Random.Range(0, 20); //issirenka random skaiciu, jis bus naudojamas atskirti,kuria morka ijungti ant platformos

        if (rnd >5 && rnd <18) //dazniausiai paprasta oranzine morka
        {
            carrots[0].SetActive(true);
            carrots[1].SetActive(false);
        }
        else if (rnd > 17) //reciausiai auksine morka
        {
            carrots[1].SetActive(true);
            carrots[0].SetActive(false);
        }
        else // jei 5 ir maziau morkos tiesiog nera
        {
            carrots[0].SetActive(false);
            carrots[1].SetActive(false);
        }
    }

    void Update()
    {
        if (!Player.GameStarted) return; //jei zaidimas neprasidejo toliau kodas neveikia

        transform.position += Vector3.left * speed * Time.deltaTime;

        if (transform.position.x < -15)
        {
            Destroy(gameObject);
        }
    }

    void OnEnable()// kai pradeda veikti kodas, StopMoving funkcija susiejama su OnDeathmetodu, kad jam veliau ivykus suveiktu StopMoving funkcija
    {
        Player.OnDeath += StopMoving;
    }

    void OnDisable()// StopMoving funkcija atsiejama nuo OnDeathmetodu, kad isvengt erroru
    {
        Player.OnDeath -= StopMoving;
    }
    
    void StopMoving()
    {
        enabled = false; //panaikina scripta, platformos
    }
}
