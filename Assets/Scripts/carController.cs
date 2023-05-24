using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class carController : MonoBehaviour
{
    public float carSpeed;
    Vector3 position;
    UiManager ui;

    // Start is called before the first frame update
    void Start()
    {
        ui = GameObject.FindObjectOfType<UiManager>();
        position = transform.position;
    }

    // Update is called once per frame
    void Update()
    {

        if (Time.time <= 15){
            carSpeed += 0.2f*Time.deltaTime;
        }

        position.x += Input.GetAxis("Horizontal") * carSpeed * Time.deltaTime;

        position.x = Mathf.Clamp(position.x, -1.65f, 1.8f);

        transform.position = position;
    }

    void OnCollisionEnter2D(Collision2D col){
        if (col.gameObject.tag == "Enemy Car"){
            Destroy (gameObject);
            ui.GameOverActivated();
        }
    }
}
