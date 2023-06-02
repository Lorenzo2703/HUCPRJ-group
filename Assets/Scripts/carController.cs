using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
using UnityEngine.Windows.Speech;
#endif
#if UNITY_ANDROID || UNITY_IOS
using static SpeechRecognizerPlugin;
#endif

public class carController: MonoBehaviour {
  public float carSpeed;
  Vector3 position;
  UiManager ui;
  public AudioManager am;
  public Text text ;
  #if UNITY_ANDROID || UNITY_IOS
  private SpeechRecognizerPlugin plugin = null;
  #endif

  #if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
  private KeywordRecognizer keywordRecognizer;
  private Dictionary <string, Action> actions = new Dictionary <string, Action> ();
  #endif

  // Start is called before the first frame update
  void Start() {
    ui = GameObject.FindObjectOfType <UiManager> ();
    am = GameObject.FindObjectOfType <AudioManager> ();

    #if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
    actions.Add("left", Left);
    actions.Add("right", Right);
    actions.Add("play", Play);
    actions.Add("menu", Menu);
    actions.Add("quit",Quit );
    keywordRecognizer = new KeywordRecognizer(actions.Keys.ToArray());
    keywordRecognizer.OnPhraseRecognized += RecognizedSpeech;
    keywordRecognizer.Start();
    #endif

    #if UNITY_ANDROID || UNITY_IOS
    plugin = SpeechRecognizerPlugin.GetPlatformPluginVersion(this.gameObject.name);
    plugin.StartListening(true, "en-EN");
    #endif

    position = transform.position;

  }

  void Update() {
   
    if (Time.time <= 20) {
      carSpeed += 0.1f * Time.deltaTime;
    }

    if (ui.useGyroscope) {
      // Use gyroscope input for car motion control
      position.x += Input.acceleration.x * carSpeed * Time.deltaTime;
    }

    #if UNITY_ANDROID || UNITY_IOS
    if (Input.touchCount > 0 && ui.useTouch) {
      Touch touch = Input.GetTouch(0);
      float touchX = touch.position.x;
      float screenWidth = Screen.width;
      float touchPercentage = touchX / screenWidth;
      // Adjust the position.x based on the touch position on the screen
      position.x = Mathf.Lerp(-1.65f, 1.8f, touchPercentage);
    }
    #endif

    if (ui.useTouch) {
      position.x += Input.GetAxis("Horizontal") * carSpeed * Time.deltaTime;
    }

    position.x = Mathf.Clamp(position.x, -1.65f, 1.8f);

    transform.position = position;

  }

  #if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
  private void RecognizedSpeech(PhraseRecognizedEventArgs speech) {
    Debug.Log(speech.text);
     if (ui.useVoice) {
    actions[speech.text].Invoke();
  }
  }
  #endif

  public void OnResult(string recognizedResult) {

    char[] delimiterChars = {
      '~'
    };
    string[] results = recognizedResult.Split(delimiterChars);

    #if UNITY_ANDROID || UNITY_IOS
    text.text = results[results.Length - 1];
    #endif

    if (results[results.Length - 1].ToLower().Contains("right")) {
      position.x += 0.9f;
    } else if (results[results.Length - 1].ToLower().Contains("left")) {
      position.x += -0.9f;
    } else if (results[results.Length - 1].ToLower() == "play") {
      SceneManager.LoadScene("SampleScene");
    } else if (results[results.Length - 1].ToLower() == "menu") {
      SceneManager.LoadScene("MenuScene");
    } else if (results[results.Length - 1].ToLower() == "quit") {
      Application.Quit();
    }
  }

  public void OnError(string recognizedError) {
    ERROR error = (ERROR) int.Parse(recognizedError);
    switch (error) {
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


  public void ActiveVoice() {
    ui.SetActive(0);
    ui.ChangeColor(3);
  }

    public void Left() {
        position.x += -0.9f;
    }

    public void Right() {
        position.x += 0.9f;
    }

    public void Play() {
        SceneManager.LoadScene("SampleScene");
    }

    public void Quit() {
        Application.Quit();
    }

    public void Menu() {
        SceneManager.LoadScene("MenuScene");
    }

  void OnCollisionEnter2D(Collision2D col) {
    if (col.gameObject.tag == "Enemy Car") {
      Destroy(gameObject);
      am.crashSound.Play();
      ui.GameOverActivated();
    }
  }

}