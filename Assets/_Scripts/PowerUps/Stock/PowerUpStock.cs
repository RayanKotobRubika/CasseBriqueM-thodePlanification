using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpStock : MonoBehaviour
{
    public static PowerUpStock Instance;

    private List<GhostPowerUp> _ghostPowerUps = new List<GhostPowerUp>();
    public List<GhostPowerUp> GhostPowerUps => _ghostPowerUps;

    private List<StrongPowerUp> _oneShotBrickPowerUps = new List<StrongPowerUp>();
    public List<StrongPowerUp> OneShotBrickPowerUps => _oneShotBrickPowerUps;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddPowerUpInGoodList(PowerUp powerUp)
    {
        var powerUpType = powerUp.GetType();
    }
}