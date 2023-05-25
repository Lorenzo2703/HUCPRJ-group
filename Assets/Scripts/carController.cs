using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Windows.Speech;

public class carController : MonoBehaviour
{
    public float carSpeed;
    Vector3 position;
    UiManager ui;
    private KeywordRecognizer keywordRecognizer;
    private Dictionary<string, Action> actions = new Dictionary<string, Action>();

    // Start is called before the first frame update
    void Start()
    {
        actions.Add("Left", Left);
        actions.Add("Right", Right);
        keywordRecognizer = new KeywordRecognizer(actions.Keys.ToArray());
        keywordRecognizer.OnPhraseRecognized += RecognizedSpeech;
        ui = GameObject.FindObjectOfType<UiManager>();
        position = transform.position;
        keywordRecognizer.Start();
    }

    private void RecognizedSpeech(PhraseRecognizedEventArgs speech)
    {
        Debug.Log(speech.text);
        actions[speech.text].Invoke();
    }

    private void Left()
    {
        if (Time.time <= 15)
        {
            carSpeed += 0.2f * Time.deltaTime;
        }

        position.x = -2;
        position.x = Mathf.Clamp(position.x, -1.65f, 1.8f);

        transform.position = position;
    }

    private void Right()
    {
        if (Time.time <= 15)
        {
            carSpeed += 0.2f * Time.deltaTime;
        }

        position.x = 2;
        position.x = Mathf.Clamp(position.x, -1.65f, 1.8f);

        transform.position = position;
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.tag == "Enemy Car")
        {
            Destroy(gameObject);
            ui.GameOverActivated();
        }
    }
}