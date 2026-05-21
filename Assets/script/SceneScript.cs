using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneScript : MonoBehaviour
{
    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void LoadLevel1()
    {
        SceneManager.LoadScene("Level1");
    }
    public void LoadLevel1_Complete()
    {
        SceneManager.LoadScene("Level1_Complete");
    }
    public void LoadLevel2()
    {
        SceneManager.LoadScene("Level2");
    }
    public void LoadLevel2_Complete()
    {
        SceneManager.LoadScene("Level2_Complete");
    }
    public void LoadLevel3()
    {
        SceneManager.LoadScene("Level3");
    }
}
