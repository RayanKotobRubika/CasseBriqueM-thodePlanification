using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class BallPowerups : MonoBehaviour
{
    private BallState _currentState;

    public enum BallState
    {
        Normal,
        Ghost,
        Strong,
        Heal
    }

    private void Awake()
    {
        _currentState = BallState.Normal;
    }

    private void Update()
    {
        PowerUp powerup = null;
        
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            if (PowerUpStock.Instance.GhostPowerUps.Count <= 0) return;

            powerup = PowerUpStock.Instance.GhostPowerUps[0];
            PowerUpStock.Instance.GhostPowerUps.RemoveAt(0);
            _currentState = BallState.Ghost;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            if (PowerUpStock.Instance.StrongPowerUps.Count <= 0) return;
            
            powerup = PowerUpStock.Instance.StrongPowerUps[0];
            PowerUpStock.Instance.StrongPowerUps.RemoveAt(0);
            _currentState = BallState.Strong;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            if (PowerUpStock.Instance.HealPowerUps.Count <= 0) return;
                
            powerup = PowerUpStock.Instance.HealPowerUps[0];
            PowerUpStock.Instance.HealPowerUps.RemoveAt(0);
            _currentState = BallState.Heal;
        }

        if (powerup == null) return;
        
        powerup.Use();
        powerup = null;
    }
    
    
    
    
}
