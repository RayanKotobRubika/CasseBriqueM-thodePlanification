using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpStock : MonoBehaviour
{
    public static PowerUpStock instance;
    
    private Dictionary<Type, IList> powerUpDictionary = new Dictionary<Type, IList>();
    public Dictionary<Type, IList> PowerUpDictionary => powerUpDictionary;

    private List<GhostPowerUp> _ghostPowerUps = new List<GhostPowerUp>();
    public List<GhostPowerUp> GhostPowerUps => _ghostPowerUps;

    private List<OneShotBrickPowerUp> _oneShotBrickPowerUps = new List<OneShotBrickPowerUp>();
    public List<OneShotBrickPowerUp> OneShotBrickPowerUps => _oneShotBrickPowerUps;
    private void Awake()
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
        powerUpDictionary[typeof(GhostPowerUp)] = _ghostPowerUps;
        powerUpDictionary[typeof(OneShotBrickPowerUp)] = _oneShotBrickPowerUps;
    }

    public void AddPowerUpInGoodList(PowerUp powerUp)
    {
        var powerUpType = powerUp.GetType();

        if (powerUpDictionary.ContainsKey(powerUpType))
        {
            powerUpDictionary[powerUpType].Add(powerUp);
            Debug.Log($"{powerUp.powerUpName} ajouté à la liste !");
        }
    }
}