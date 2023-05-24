using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UiManager : MonoBehaviour
{

    public Text scoreText;
    int score;
    bool gameOver;
    public Button[] buttons;

    // Start is called before the first frame update
    void Start()
    {
        score=0;  
        gameOver = false;
        InvokeRepeating("UpdateScore", 1.0f, 0.5f); 
    }

    // Update is called once per frame
    void Update()
    {
        
        scoreText.text = "Score: " + score;
    }

    void UpdateScore(){
        
        if(!gameOver){
            score += 1;
        }
    }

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


}
