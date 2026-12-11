using System.Collections;
using System.Collections.Generic;
using System.Data;
using UnityEngine;

public class Stats : MonoBehaviour
{
    public int score;
    public int lives;
    public float timeRemaining;
       
    private void Update()
    {
        UpdateTimer();
    }
    public void AddScore(int amount)
    {
        score += amount;
    }

    private void UpdateTimer()
    {
        timeRemaining -= Time.deltaTime;
        if(timeRemaining<0)
        {
            timeRemaining = 0;
        }
    }
    public void ReduceLife()
    {
        lives--;
        if(lives < 0)
        {
            lives = 0;
        }
    }
    public void ResetStats()
    {
        lives = 0;
        score = 0;
    }
}
