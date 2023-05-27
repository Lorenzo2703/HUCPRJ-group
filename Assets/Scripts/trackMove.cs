using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class trackMove : MonoBehaviour
{

    public float speed;
    Vector2 offset;

    // Start is called before the first frame update
    void Start()
    {
        speed = 0.02f;
    }

    // Update is called once per frame
    void Update()
    {

        // if (Time.time <= 20){
            speed += 0.03f*Time.deltaTime;
        //}
        

        
        offset=new Vector2(0,Time.time*speed);
        GetComponent<Renderer>().material.mainTextureOffset=offset;
    }
}
