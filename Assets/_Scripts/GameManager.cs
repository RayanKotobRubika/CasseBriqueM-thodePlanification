using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; } = null;

    public RacketHealth Racket;
    public BallMovement Ball;
    public BrickCollision[,] Bricks;

    public bool BricksAreEnabled;
    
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
    
    private void Start()
    {
        BricksAreEnabled = true;
    }
    
    public void HandleBallLoss()
    {
        Ball.transform.position = Ball.BallSpawnPoint.position;
        Ball.SetBallDirection(Vector2.zero);
        Racket.LoseBall();
    }

    public void GameLost()
    {
        // TODO : HANDLE GAME OVER LOGIC
    }

    public void ToggleBricks()
    {
        foreach (BrickCollision brick in Bricks)
        {
            brick.GetComponent<BoxCollider2D>().enabled = !BricksAreEnabled;
        }

        BricksAreEnabled = !BricksAreEnabled;
    }
}
