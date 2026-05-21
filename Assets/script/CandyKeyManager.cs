using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class CandyKeyManager : MonoBehaviour
{
    public TMP_Text candyCounterText; // Referensi ke UI text untuk jumlah CandyKey
    private int candyCollected = 0; // Jumlah CandyKey yang dikumpulkan player
    private int requiredCandy = 3; // Jumlah CandyKey yang dibutuhkan di default level1
    private string nextScene = "Level1_Complete"; // Scene berikutnya setelah level selesai

    private StaminaManager staminaManager; // Referensi ke script StaminaManager
    private HashSet<GameObject> collectedCandyKeys = new HashSet<GameObject>(); //menyimpan object yang sudah dikumpulkan
    private bool isLevelComplete = false; //mencegah multiple scene loads

    public AudioSource candyKeyMusic; // AudioSource untuk musik tambahan ketika CandyKey diambil

    // Start is called before the first frame update
    void Start()
    {
        staminaManager = FindObjectOfType<StaminaManager>(); // Cari komponen StaminaManager di scene
        ConfigureLevelSettings();
        UpdateCandyCounterText();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("CandyKey")) //Jika player menyentuh CandyKey
        {
            PlayCandyKeyMusic(); // Mainkan musik tambahan
            if (collectedCandyKeys.Contains(other.gameObject)) return; //cegah kehitung ulang

            collectedCandyKeys.Add(other.gameObject); //tandai object yg dikumpulkan
            candyCollected++;
            UpdateCandyCounterText();

            Destroy(other.gameObject); //Menghancurkan object CandyKey setelah diambil

            if (staminaManager != null)
            {
                staminaManager.CollectCandyKey(); //buat mengurangi stamina
            }
            if (!isLevelComplete && candyCollected >= requiredCandy) //cek jumlah candykey apakah cukup buat menyelesaikan level1
            {
                isLevelComplete = true; //tandai bahwa level selesai
                SceneManager.LoadScene(nextScene);
            }
        }
    }

    void UpdateCandyCounterText()
    {
        candyCounterText.text = candyCollected.ToString();
    }

    void ConfigureLevelSettings()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        if (currentScene == "Level1")
        {
            requiredCandy = 3;
            nextScene = "Level1_Complete";
        }
        else if (currentScene == "Level2")
        {
            requiredCandy = 6;
            nextScene = "Level2_Complete";
        }
    }
    private void PlayCandyKeyMusic()
    {
       
            if (candyKeyMusic != null)
            {
                Debug.Log("Playing CandyKey Music...");
                candyKeyMusic.PlayOneShot(candyKeyMusic.clip); // Mainkan musik menggunakan PlayOneShot
            }
            else
            {
               // Debug.LogError("CandyKey Music AudioSource is not assigned!");
            }
        }

    
}
