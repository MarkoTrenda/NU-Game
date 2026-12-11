using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Collections;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public TMP_Text livesText;

    private void Start()
    {
        UpdateUI();
    }
    private void Update()
    {
        UpdateUI();
    }
    private void UpdateUI()
    {
        scoreText.text = "Score: " + FindAnyObjectByType<Stats>().score;
        timerText.text = "Timer: " + FindAnyObjectByType<Stats>().timeRemaining.ToString("F1");
        livesText.text = "Lives: " + FindAnyObjectByType<Stats>().lives;
    }
}
