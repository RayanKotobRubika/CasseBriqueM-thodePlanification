public class GhostPowerUp : PowerUp
{
    public override void UsePowerUp()
    {
        GameManager.Instance.ToggleBricks();
    }
}