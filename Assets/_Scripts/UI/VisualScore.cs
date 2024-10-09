using TMPro;
using UnityEngine;

public class VisualScore : MonoBehaviour
{
    public static VisualScore instance;
    
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private TextMeshProUGUI currentScoreText;
    [SerializeField] private TextMeshProUGUI lifeCountText;

    private void Awake()
    {
        PreInitialize();
    }

    private void PreInitialize()
    {
        CreateSingleton();
    }

    private void CreateSingleton()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        Initialize();
    }

    private void Initialize()
    {
        UpdateCurrentScoreText(0);
    }

    private void Update()
    {
        UpdateLifeCountText();
    }

    private void UpdateLifeCountText()
    {
        lifeCountText.text = "x " + GameManager.Instance.CurrentRacketHealth.CurrentBallNumber;
    }

    public void UpdateCurrentScoreText(int currentScore)
    {
        currentScoreText.text = "" + currentScore;
    }

    public void UpdateHighScoreText(int currentHighScore)
    {
        highScoreText.text = "" + currentHighScore;
    }
}