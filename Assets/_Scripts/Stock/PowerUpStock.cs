using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpStock : MonoBehaviour
{
    private Dictionary<Type, IList> PowerUpDictionary = new Dictionary<Type, IList>();

    private List<GhostPowerUp> _ghostPowerUps = new List<GhostPowerUp>();
    private List<ElectricPowerUp> _electriPowerUps = new List<ElectricPowerUp>();

    private void Start()
    {
        PowerUpDictionary[typeof(GhostPowerUp)] = _ghostPowerUps;
        PowerUpDictionary[typeof(ElectricPowerUp)] = _electriPowerUps;
    }

    public void AddPowerUpInGoodList(PowerUp powerUp)
    {
        var powerUpType = powerUp.GetType();

        if (PowerUpDictionary.ContainsKey(powerUpType))
        {
            PowerUpDictionary[powerUpType].Add(powerUp);
            Debug.Log($"{powerUp.powerUpName} ajouté à la liste !");
        }
    }
}