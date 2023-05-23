using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCarMove : MonoBehaviour
{
    public float speed = 10.0f;

    // Start is called before the first frame update
    void Start()
    {
        speed = 10.0f;  
    }

    // Update is called once per frame
    void Update()
    {
        // if (Time.time <= 50){
            speed += 0.5f*Time.deltaTime;
        // }

        transform.Translate(new Vector3(0, 1, 0)*speed*Time.deltaTime);

    }
}
