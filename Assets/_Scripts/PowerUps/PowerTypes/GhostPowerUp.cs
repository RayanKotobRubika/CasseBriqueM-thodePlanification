using UnityEngine;

public class GhostPowerUp : PowerUp
{
    private void Awake()
    {
        Type = PowerUpList.Ghost;
    }

    public override void Use()
    {
        GameManager.Instance.ToggleBricks();
    }
}