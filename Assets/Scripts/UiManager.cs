using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UiManager: MonoBehaviour {

  public Text scoreText;

  int score;
  int highScore;
  bool gameOver;
  carController car;
  public Button[] buttons;
  
  public bool useGyroscope = false;
  public bool useTouch = true;
  public bool useVoice = false;

  // Start is called before the first frame update
  void Start() {
    score = 0;
    highScore = PlayerPrefs.GetInt("highScore");
    gameOver = false;
    InvokeRepeating("UpdateScore", 1.0f, 0.5f);
    car = GameObject.FindObjectOfType <carController> ();
    SetActive(PlayerPrefs.GetInt("Active"));
    ChangeColor(PlayerPrefs.GetInt("index"));
  }

  // Update is called once per frame
  void Update() {
    scoreText.text = "HighScore:"+highScore+"\nScore: " + score;
  }

  void UpdateScore() {
    if (!gameOver) {
      score += 1;
    }
  }

  public void GameOverActivated() {
    gameOver = true;
    if (score > highScore) {
      highScore = score;
      PlayerPrefs.SetInt("highScore", highScore);
    }
    for(int i = 0; i < buttons.Length; i++) {
      buttons[i].gameObject.SetActive(true);
      #if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
      if (i == 4) {
        buttons[i].gameObject.SetActive(false);
      }
      #endif
    }

  }

  public void Pause() {
    Time.timeScale = Time.timeScale == 1 ? 0 : 1;
  }

  public void Play() {
    SceneManager.LoadScene("SampleScene");
  }

  public void Menu() {
    SceneManager.LoadScene("MenuScene");
  }

  public void Quit() {
    Application.Quit();
  }

  public void ChangeColor(int index) {
    PlayerPrefs.SetInt("index", index);
    switch (index)
  {
    case 3: 
    buttons[index].GetComponent <Image> ().color = Color.white;
    buttons[index+1].GetComponent <Image> ().color = Color.gray;
    buttons[index+2].GetComponent <Image> ().color = Color.gray;    
    SetActive(0);     
        break;
    case 4:
    buttons[index].GetComponent <Image> ().color = Color.white;
    buttons[index-1].GetComponent <Image> ().color = Color.gray;
    buttons[index+1].GetComponent <Image> ().color = Color.gray;
    SetActive(1);
        break;
    case 5:
    buttons[index].GetComponent <Image> ().color = Color.white;
    buttons[index-1].GetComponent <Image> ().color = Color.gray;
    buttons[index-2].GetComponent <Image> ().color = Color.gray;
    SetActive(2);    
        break;
    default:
        break;
}
   }

   public void SetActive(int index) {
    PlayerPrefs.SetInt("Active", index);

    switch (index)
  {
    case 0:
    useGyroscope = false;
    useTouch = false;
    useVoice = true;
        break;
    case 1:
    useGyroscope = true;
    useTouch = false;
    useVoice = false;
        break;
    case 2:
    useGyroscope = false;
    useTouch = true;
    useVoice = false;
        break;
    default:
        break;
  }
}
}