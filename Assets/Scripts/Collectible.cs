using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collectible : MonoBehaviour
{
    [SerializeField] int score;
    private void OnTriggerEnter2D(Collider2D other)

    {
        if (other.gameObject.CompareTag("Player"))
        {
            FindAnyObjectByType<Stats>().AddScore(score);
            Debug.Log("Give Player coins");
            Destroy(gameObject);

        }


    }



    }
