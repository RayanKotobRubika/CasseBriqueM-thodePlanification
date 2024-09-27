using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RacketHealth : MonoBehaviour
{
    public int InitialBallNumber;
    private int _currentBallNumber;
    
    void Start()
    {
        _currentBallNumber = InitialBallNumber;
    }

    void Update()
    {
        
    }
}
