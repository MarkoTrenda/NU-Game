using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checpkpoint : MonoBehaviour
{
    public SpriteRenderer flag;
    bool isTriggered;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if(isTriggered)
            {
                return;
            }
            other.GetComponent<PlayerRespawn>().SetCheckpoint(transform);
            flag.color = Color.green;
            isTriggered = true;


        }
    }
}
