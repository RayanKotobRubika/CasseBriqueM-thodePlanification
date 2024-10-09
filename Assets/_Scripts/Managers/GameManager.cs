using UnityEngine;
using UnityEngine.Serialization;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; } = null;

    [Header("Racket")] public RacketHealth CurrentRacketHealth;
    public RacketMovement CurrentRacketMovement;
    public RacketColor CurrentRacketColor;

    [Header("Ball")] public BallMovement CurrentBallMovement;
    public BallAnimation CurrentBallAnimation;
    public BallCollision CurrentBallCollision;
    public BallColor CurrentBallColor;

    [field: Header("Bricks")] public GridManager GridCreator;

    public bool BricksAreEnabled { get; private set; }
    public BrickCollision[,] Bricks { get; private set; }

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
}