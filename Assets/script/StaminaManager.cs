using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StaminaManager : MonoBehaviour
{
    private float maxStamina = 100f;
    private float currentStamina;
    private bool isMoving = false;
    private int currentCandyKeyCount = 0;

    public float gameTime = 120f;
    private float remainingTime;

    public TMP_Text staminaText;

    private bool isGameOver = false;

    // Start is called before the first frame update
    void Start()
    {
        currentStamina = maxStamina;
        remainingTime = gameTime;
        UpdateStaminaUI();
    }

    // Update is called once per frame
    void Update()
    {
        if (isGameOver) return;

        if (isMoving) // stamina berkurang jika player bergerak
        {
            currentStamina -= 3f * Time.deltaTime;
            if (currentStamina <= 0)
            {
                currentStamina = 0;
                GameOver();
                return;
            }
        }
        UpdateStaminaUI();
    }

    public void PlayerMovement(bool moving)
    {
        isMoving = moving;
    }

    public void CollectCandyKey()
    {
        currentCandyKeyCount++;
        currentStamina += 30f;

        if (currentStamina > maxStamina)
        {
            currentStamina = maxStamina;
        }
        UpdateStaminaUI();
    }

    private void UpdateStaminaUI()
    {
        staminaText.text = Mathf.RoundToInt(currentStamina) + "%";
    }

    private void GameOver()
    {
        isGameOver = true;
        SceneManager.LoadScene("Level2_GameOver");
    }
}
