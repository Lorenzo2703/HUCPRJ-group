using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using static SpeechRecognizerPlugin;

// using UnityEngine.Windows.Speech;

public class UiManager : MonoBehaviour
{

    public Text scoreText;
    public Text text;

    int score;
    bool gameOver;
    public Button[] buttons;
    private SpeechRecognizerPlugin plugin = null;
    carController car;
    
    // private KeywordRecognizer keywordRecognizer;
    // private Dictionary<string, Action> actions = new Dictionary<string, Action>();
    

    // Start is called before the first frame update
    void Start()
    {
        plugin = SpeechRecognizerPlugin.GetPlatformPluginVersion(this.gameObject.name);
        car = GameObject.FindWithTag("Player").GetComponent<carController>();
        plugin.StartListening(true, "en-US");
        score=0;  
        gameOver = false;
        InvokeRepeating("UpdateScore", 1.0f, 0.5f); 

        // actions.Add("Left", Left);
        // actions.Add("Right", Right);
        // keywordRecognizer = new KeywordRecognizer(actions.Keys.ToArray());
        // keywordRecognizer.OnPhraseRecognized += RecognizedSpeech;
        // keywordRecognizer.Start();
    }

    // Update is called once per frame
    void Update()
    {
        scoreText.text = "Score: " + score;
    }

    // private void RecognizedSpeech(PhraseRecognizedEventArgs speech)
    // {
    //     Debug.Log(speech.text);
    //     actions[speech.text].Invoke();
    // }

    void UpdateScore(){
        
        if(!gameOver){
            score += 1;
        }
    }

    //  public void Left()
    // {
    //      car.Left();        
    // }

    // public void Right()
    // {
    //         Debug.Log("Right");
    //         car.Right();
    // }

    public void GameOverActivated()
    {
        gameOver = true;
        foreach (Button button in buttons)
        {
            button.gameObject.SetActive(true);
        }
        

    }

    public void Pause()
    {
        if (Time.timeScale == 1)
        {
            Time.timeScale = 0;
        }
        else if (Time.timeScale == 0)
        {
            Time.timeScale = 1;
        }

    }

    public void Play()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void Menu()
    {
        SceneManager.LoadScene("MenuScene");
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void OnResult(string recognizedResult){

    char[] delimiterChars = { '~' };
    string[] results = recognizedResult.Split(delimiterChars);
    Debug.Log(results[results.Length-1]);

    text.text = results[results.Length-1];


    if(results[results.Length-1].ToLower()=="right"){
        car.Right();
    }
    else if(results[results.Length-1].ToLower()=="left"){
        car.Left();
       }
    else if(results[results.Length-1].ToLower()=="play"){
        SceneManager.LoadScene("SampleScene");
    }
    else if(results[results.Length-1].ToLower()=="menu"){
        SceneManager.LoadScene("MenuScene");
    }
    else if(results[results.Length-1].ToLower()=="quit"){
         Application.Quit();
    }
}

public void OnError(string recognizedError)
{
    ERROR error = (ERROR)int.Parse(recognizedError);
    switch (error)
    {
        case ERROR.UNKNOWN:
            Debug.Log("<b>ERROR: </b> Unknown");
            break;
        case ERROR.INVALID_LANGUAGE_FORMAT:
            Debug.Log("<b>ERROR: </b> Language format is not valid");
            break;
        default:
            break;
    }
}


}
