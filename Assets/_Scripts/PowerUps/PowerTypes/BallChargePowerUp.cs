public class BallChargePowerUp : PowerUp
{
    public override void UsePowerUp()
    {
        GameManager.Instance.CurrentRacketHealth.AddBallCharge();
    }
}