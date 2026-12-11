using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    public Transform respawnPoint;
  private Rigidbody2D rb;
    
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    public void SetCheckpoint(Transform point)
    {
        respawnPoint = point;
    }

    public void Respawn()
    {
        transform.position = respawnPoint.position;
        rb.velocity = Vector2.zero;
        
        FindAnyObjectByType<Stats>().ResetStats();
    }
}
