using TMPro;
using UnityEngine;

public class VisualScore : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _highScoreText;
    [SerializeField] private TextMeshProUGUI _currentScoreText;
    [SerializeField] private TextMeshProUGUI _lifeCountText;

    private void Start()
    {
        Initialize();
    }

    private void Initialize()
    {
        UpdateCurrentScoreText(0);
    }

    public void UpdateLifeCountText(int ballNumber)
    {
        _lifeCountText.text = "x " + ballNumber;
    }

    public void UpdateCurrentScoreText(int currentScore)
    {
        _currentScoreText.text = "" + currentScore;
    }

    public void UpdateHighScoreText(int currentHighScore)
    {
        _highScoreText.text = "" + currentHighScore;
    }
}