using UnityEngine;
using UnityEngine.Serialization;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; } = null;

    [Header("Racket")]
    public RacketHealth CurrentRacketHealth;
    public RacketMovement CurrentRacketMovement;
    public RacketColor CurrentRacketColor;
    
    [Header("Ball")]
    public BallMovement CurrentBallMovement;
    public BallAnimation CurrentBallAnimation;
    public BallCollision CurrentBallCollision;
    public BallColor CurrentBallColor;

    [Header("Bricks")]
    public GridManager GridCreator;
    public bool BricksAreEnabled { get; private set; }
    public BrickCollision[,] Bricks { get; private set; }

    [Header("UI")] 
    public VisualScore CurrentVisualScore;

    [Header("Score")] 
    private int _highscore;
    private int _score;
    [SerializeField] private int _scoreOnBrickDamage;
    [SerializeField] private int _scoreOnBrickDestory;
    [SerializeField] private int _scoreOnBoardClear;
    
    [SerializeField] private GameObject looseScreen;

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
        CurrentBallCollision.ToggleCollider();
        CurrentBallMovement.transform.position = CurrentBallMovement.BallSpawnPoint.position;
        CurrentBallMovement.SetBallDirection(Vector2.zero);
        CurrentRacketHealth.LoseBall();
        CurrentVisualScore.UpdateLifeCountText(CurrentRacketHealth.CurrentBallNumber);
    }

    public void GameLost()
    {
        Time.timeScale = 0;
        looseScreen.SetActive(true);
    }

    public void ToggleBricks()
    {
        foreach (BrickCollision brick in Bricks)
        {
            // brick.DisableColliders(!BricksAreEnabled);
        }

        BricksAreEnabled = !BricksAreEnabled;
    }

    public void ScoreBrickDamage()
    {
        _score += _scoreOnBrickDamage;
        CurrentVisualScore.UpdateCurrentScoreText(_score);
    }
    
    public void ScoreBrickDestroyed()
    {
        _score += _scoreOnBrickDestory;
        CurrentVisualScore.UpdateCurrentScoreText(_score);
    }
    
    public void ScoreBoardDestroy()
    {
        _score += _scoreOnBoardClear;
        CurrentVisualScore.UpdateCurrentScoreText(_score);
    }

    public void RemoveBrickFromList(BrickCollision brick)
    {
        for (int i = 0; i < 1; i++)
        {
            for (int j = 0; j < 1; j++)
            {
                if (Bricks[i, j].gameObject == brick.gameObject)
                {
                    Bricks[i, j] = null;
                    return;
                }
            }
        }
    }

    public void HandleEmptyGrid()
    {
        for (int i = 0; i < 1; i++)
        {
            for (int j = 0; j < 1; j++)
            {
                if (Bricks[i, j] != null)
                {
                    return;
                }
            }
        }
        AudioManager.Instance.PlaySFX("PowerUp");
        ScoreBoardDestroy();
        GridCreator.GenerateRandomGrid();
    }
}