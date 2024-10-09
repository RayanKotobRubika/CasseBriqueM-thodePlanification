using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpStock : MonoBehaviour
{
    public static PowerUpStock instance;

    private Dictionary<Type, IList> PowerUpDictionary = new Dictionary<Type, IList>();

    private List<GhostPowerUp> _ghostPowerUps = new List<GhostPowerUp>();
    private List<HealPowerUp> _healPowerUps = new List<HealPowerUp>();
    private List<BallChargePowerUp> _ballChargePowerUps = new List<BallChargePowerUp>();
    private List<StrongPowerUp> _strongPowerUps = new List<StrongPowerUp>();
    //   private List<ElectricPowerUp> _electriPowerUps = new List<ElectricPowerUp>();

    public static bool powerUpUsed;

    public enum PowerUpTypes
    {
        Ghost,
        Heal,
        Charge,
        Strong,
    }

    public PowerUpTypes selectedPowerUpType = PowerUpTypes.Ghost;

    public IList selectedPowerList;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        Initialize();
    }

    private void Initialize()
    {
        AddListToDictionary();
        // CheckPowerUpDictionary();
        SwitchDictionary();
    }

    private void AddListToDictionary()
    {
        PowerUpDictionary.Add(typeof(GhostPowerUp), _ghostPowerUps);
        PowerUpDictionary.Add(typeof(HealPowerUp), _healPowerUps);
        PowerUpDictionary.Add(typeof(BallChargePowerUp), _ballChargePowerUps);
        PowerUpDictionary.Add(typeof(StrongPowerUp), _strongPowerUps);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && selectedPowerList.Count > 0)
        {
            RemoveFirstSelectedPowerUp();
            // bool disant qu'on est sous l'effet d'un truc
        }
    }

    public void AddPowerUpInList(PowerUp powerUp)
    {
        var powerUpType = powerUp.GetType();

        if (PowerUpDictionary.ContainsKey(powerUpType))
        {
            PowerUpDictionary[powerUpType].Add(powerUp);
            powerUpUsed = true;
            //Debug.Log($"{powerUp.powerUpName} ajouté à la liste !");
        }
    }

    private void SwitchDictionary()
    {
        switch (selectedPowerUpType)
        {
            case PowerUpTypes.Ghost:
                selectedPowerList = PowerUpDictionary[typeof(GhostPowerUp)];
                break;
            case PowerUpTypes.Heal:
                selectedPowerList = PowerUpDictionary[typeof(HealPowerUp)];
                break;
            case PowerUpTypes.Charge:
                selectedPowerList = PowerUpDictionary[typeof(BallChargePowerUp)];
                break;
            case PowerUpTypes.Strong:
                selectedPowerList = PowerUpDictionary[typeof(StrongPowerUp)];
                break;
        }

        VisualSelectedPowerUp.instance.UpdateText();
    }

    public void IncrementPowerUpType()
    {
        selectedPowerUpType =
            (PowerUpTypes)(((int)selectedPowerUpType + 1) % Enum.GetValues(typeof(PowerUpTypes)).Length);
        SwitchDictionary();
    }

    public void DecrementPowerUpType()
    {
        selectedPowerUpType = (PowerUpTypes)(((int)selectedPowerUpType - 1) +
                                             Enum.GetValues(typeof(PowerUpTypes)).Length %
                                             Enum.GetValues(typeof(PowerUpTypes)).Length);
        if (selectedPowerUpType < 0)
        {
            selectedPowerUpType += Enum.GetValues(typeof(PowerUpTypes)).Length;
        }

        SwitchDictionary();
    }

    private void CheckPowerUpDictionary()
    {
        CheckThisPowersList(typeof(GhostPowerUp));
        CheckThisPowersList(typeof(HealPowerUp));
        CheckThisPowersList(typeof(BallChargePowerUp));
        CheckThisPowersList(typeof(StrongPowerUp));
    }

    private void CheckThisPowersList(Type type)
    {
        //Show list count
        //  Debug.Log(PowerUpDictionary[type].Count);

        foreach (var powerUp in PowerUpDictionary[type])
        {
            Debug.Log((powerUp as PowerUp).powerUpName);
        }
    }

    private void RemoveThisPowerUp(PowerUp powerUp)
    {
        if (PowerUpDictionary[powerUp.GetType()].Contains(powerUp))
        {
            PowerUpDictionary[powerUp.GetType()].Remove(powerUp);
        }
    }

    private void RemoveFirstSelectedPowerUp()
    {
        if (selectedPowerList != null && selectedPowerList.Count > 0)
        {
            PowerUp powerUpToRemove = selectedPowerList[0] as PowerUp;

            if (powerUpToRemove != null)
            {
                powerUpToRemove.UsePowerUp();
                RemoveThisPowerUp(powerUpToRemove);
                VisualSelectedPowerUp.instance.UpdateText();
            }
        }
    }
}