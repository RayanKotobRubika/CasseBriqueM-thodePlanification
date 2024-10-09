using TMPro;
using UnityEngine;

public class VisualScore : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI highScoreNumber;
    [SerializeField] private TextMeshProUGUI currentScoreNumber;
    [SerializeField] private TextMeshProUGUI lifeNumber;

    private void UpdateLifeNumber()
    {
        lifeNumber.text = "x " + GameManager.Instance.CurrentRacketHealth.CurrentBallNumber;
    }

    private void Update()
    {
        UpdateLifeNumber();
    }

    private void UpdateSpecificText()
    {
        
    }
}
