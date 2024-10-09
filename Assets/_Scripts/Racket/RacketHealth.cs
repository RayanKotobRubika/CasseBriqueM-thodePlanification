using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RacketHealth : MonoBehaviour
{
    public int InitialBallNumber;
    private int _currentBallNumber;

    public int CurrentBallNumber
    {
        get => _currentBallNumber;
        private set => _currentBallNumber = value;
    }
    
    void Start()
    {
        _currentBallNumber = InitialBallNumber;
    }
    
    public void LoseBall()
    {
        _currentBallNumber--;
        Debug.Log(_currentBallNumber);
        if (_currentBallNumber <= 0)
            GameManager.Instance.GameLost();
    }

    public void AddBallCharge()
    {
        _currentBallNumber++;
        Debug.Log(_currentBallNumber);
    }
}
