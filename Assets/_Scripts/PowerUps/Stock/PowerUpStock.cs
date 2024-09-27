using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpStock : MonoBehaviour
{
    public static PowerUpStock Instance;

    private List<GhostPowerUp> _ghostPowerUps = new List<GhostPowerUp>();
    public List<GhostPowerUp> GhostPowerUps => _ghostPowerUps;

    private List<StrongPowerUp> _strongPowerUps = new List<StrongPowerUp>();
    public List<StrongPowerUp> StrongPowerUps => _strongPowerUps;

    private List<HealPowerUp> _healPowerUp = new List<HealPowerUp>();
    public List<HealPowerUp> HealPowerUps => _healPowerUp;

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

    private void Update()
    {
        Debug.Log("Ghost : "+GhostPowerUps.Count);
        Debug.Log("Strong : "+StrongPowerUps.Count);
        Debug.Log("Heal : "+HealPowerUps.Count);
    }

    public void AddPowerUpInList(PowerUp powerUp)
    {
        switch (powerUp.Type)
        {
            case PowerUp.PowerUpList.Ghost:
                GhostPowerUp ghost = powerUp.GetComponent<GhostPowerUp>();
                GhostPowerUps.Add(ghost);
                break;

            case PowerUp.PowerUpList.Strong:
                StrongPowerUp strong = powerUp.GetComponent<StrongPowerUp>();
                StrongPowerUps.Add(strong);
                break;

            case PowerUp.PowerUpList.Heal:
                HealPowerUp heal = powerUp.GetComponent<HealPowerUp>();
                HealPowerUps.Add(heal);
                break;

            case PowerUp.PowerUpList.BallCharge:
                BallChargePowerUp ballCharge = powerUp.GetComponent<BallChargePowerUp>();
                ballCharge.Use();
                break;
        }
    }
}