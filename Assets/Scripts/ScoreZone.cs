using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreZone : MonoBehaviour
{
    GameManager manager;

    private void Start()
    {
        // manager = FindObjectOfType<GameManager>();
        manager = FindFirstObjectByType<GameManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Ball")) return;

        if (CompareTag("PlayerZone"))
        {
            manager.opponentWin.Invoke();
        }
        else if (CompareTag("OpponentZone"))
        {
            manager.playerWin.Invoke();
        }
    }
}
