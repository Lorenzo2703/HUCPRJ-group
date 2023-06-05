using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class carSpawner : MonoBehaviour
{
    public GameObject[] cars;
    int carNo;
    int lane;
    public float timer;
    public float[] xPos;

    System.Random random = new System.Random(); 


    
    // Start is called before the first frame update
    void Start()
    {
        timer = 5f;
        xPos = new float[4]{-1.35f, -0.45f, 0.5f, 1.45f};
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
        if( timer <= 0)
        {
            carNo = Random.Range(0,7);
            lane = Random.Range(0,4);
            Vector3 carPos = new Vector3(xPos[lane] , transform.position.y, transform.position.z);
            Instantiate(cars[carNo], carPos, transform.rotation);
          
            timer =  (float)random.NextDouble() + 1.5f;
        }
    }
}
