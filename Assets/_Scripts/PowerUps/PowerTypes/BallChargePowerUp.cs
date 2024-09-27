using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallChargePowerUp : PowerUp
{
    private void Awake()
    {
        Type = PowerUpList.BallCharge;
    }

    public override void Use()
    {
        GameManager.Instance.Racket.AddBallCharge();
    }
}
