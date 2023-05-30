using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class carController : MonoBehaviour
{
    public float carSpeed;
    Vector3 position;
    UiManager ui;
    public AudioManager am;

    

    // Start is called before the first frame update
    void Start()
    {
      
        ui = GameObject.FindObjectOfType<UiManager>();
        am = GameObject.FindObjectOfType<AudioManager>();
        position = transform.position;
        
    }

    

    void Update()
    {

        if (Time.time <= 20){
            carSpeed += 0.1f*Time.deltaTime;
        }

        position.x += Input.GetAxis("Horizontal") * carSpeed * Time.deltaTime;
        position.x = Mathf.Clamp(position.x, -1.65f, 1.8f);

        transform.position = position;

    }


    public void Left()
    {
        position.x += -0.9f*Time.deltaTime;
        
    }

    public void Right()
    {
        position.x += 0.9f*Time.deltaTime;
   
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.tag == "Enemy Car")
        {
            Destroy(gameObject);
            am.crashSound.Play();
            ui.GameOverActivated();
        }
    }


}