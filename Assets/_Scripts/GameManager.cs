using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; } = null;

    public RacketHealth Racket;
    public BallMovement Ball;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        else
        {
            Instance = this;
        }
        DontDestroyOnLoad(this.gameObject);
    }

    private void HandleBallLoss()
    {
        transform.position = Ball.BallSpawnPoint.position;
        Ball.SetBallDirection(Vector2.zero);
        Racket.LoseBall();
    }

    public void GameLost()
    {
        
    }
}
