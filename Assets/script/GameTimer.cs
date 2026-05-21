using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameTimer : MonoBehaviour
{
    public float timeRemainingLevel1 = 60f; //Waktu permainan level1
    public float timeRemainingLevel2 = 120f; //Waktu permainan level2
    public TMP_Text timerCounterText; //Referensi ke UI Text yang nampilin timer
    private bool isGameActive = true;
    private float timeRemaining; // Waktu tersisa saat ini

    // Start is called before the first frame update
    void Start()
    {
        //tentukan waktu awal berdasarkan level yang aktif
        string currentScene = SceneManager.GetActiveScene().name;
        if (currentScene == "Level1")
        {
            timeRemaining = timeRemainingLevel1;
        }
        else if (currentScene == "Level2")
        {
            timeRemaining = timeRemainingLevel2;
        }
        else
        {
            Debug.LogError("GameTimer tidak dikonfigurasi untuk level ini");
            isGameActive = false;
        }
        UpdateTimerCounterText();
    }

    // Update is called once per frame
    void Update()
    {
        if (isGameActive)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime; //Kurangi waktu per detik
                UpdateTimerCounterText(); //Update UI Textnya
            }
            else
            {
                EndGame(); //Akhiri permaianan jika waktu habis
            }
        }
    }

    void UpdateTimerCounterText()
    {
        //format waktu dalam menit:detik
        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);
        timerCounterText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    void EndGame()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        isGameActive = false;
        timeRemaining = 0;
        UpdateTimerCounterText();

        //tentukan scene game over berdasarkan level saat ini
        if (currentScene == "Level1")
        {
            //Tampilkan Game Over
            Debug.Log("Waktu habis di Level1! Game Over");
            SceneManager.LoadScene("Level1_GameOver"); //Ganti ke scene game over level1
        }
        else if (currentScene == "Level2")
        {
            //Tampilkan Game Over
            Debug.Log("Waktu habis di level2! Game Over");
            SceneManager.LoadScene("Level2_GameOver"); //Ganti ke scene game over level2
        }

    }
}
