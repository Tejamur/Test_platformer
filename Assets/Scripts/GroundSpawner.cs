using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundSpawner : MonoBehaviour
{
    //Private kintamieji
    private float lastSpawnTime;

    //Public kintamieji
    public List<GameObject> groundPrefabs;
    public float cooldown = 1.5f;
    public Player player;

    void Update()
    {

        if (Time.time - lastSpawnTime > cooldown) 
        { 
            lastSpawnTime = Time.time; 
            GameObject ground = groundPrefabs[Random.Range(0, groundPrefabs.Count)]; 
            Instantiate(ground); 
        }
    }
}
