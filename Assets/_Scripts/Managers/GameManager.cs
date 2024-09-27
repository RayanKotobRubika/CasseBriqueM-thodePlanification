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

    public GridManager GridCreator;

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

        PreInitializeGame();
    }

    private void Start()
    {
        InitializeGame();
    }

    private void PreInitializeGame()
    {
        Bricks = new BrickCollision[8, 5];
    }

    private void InitializeGame()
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
            brick.DisableColliders(!BricksAreEnabled);
        }

        BricksAreEnabled = !BricksAreEnabled;
    }
}