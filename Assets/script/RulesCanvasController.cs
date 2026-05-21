using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RulesCanvasController : MonoBehaviour
{
    public GameObject rulesCanvas; //referensi ke canvas rules
    public camera cameraController; //referensi ke script camera
    //public bool isGamePaused = true; //status game (resume/pause)

    // Start is called before the first frame update
    void Start()
    {
        rulesCanvas.SetActive(true); //munculkan canvas rules saat game dimulai
        PauseGame();
    }

/*    public void StartGame()
    {
        rulesCanvas.SetActive(false);
        ResumeGame();
    }*/

    public void PauseGame() //hentikan semua aktivitas game
    {
        Time.timeScale = 0; //hentikan waktu di Unity
        //isGamePaused = true;
        rulesCanvas.SetActive(true);
        cameraController.SetPaused(true); //hentikan camera
    }

    public void ResumeGame() //lanjutkan semua aktivitas game
    {
        Time.timeScale = 1; //waktu berjalan normal
        //isGamePaused = false;
        rulesCanvas.SetActive(false);
        cameraController.SetPaused(false); //aktifkan camera
    }

    public void ShowRules()
    {
        rulesCanvas.SetActive(true); //nampilin canvas rules
        PauseGame();
    }

    public void CloseRules()
    {
        rulesCanvas.SetActive(false); //sembunyikan canvas rules
        ResumeGame();
    }
}
