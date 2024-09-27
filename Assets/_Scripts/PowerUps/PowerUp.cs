using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public PowerUpList Type;
    
    public enum PowerUpList
    {
        Ghost,
        Strong,
        Heal,
        BallCharge
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.gameObject.GetComponent<RacketMovement>()) return;
        
        other.GetComponent<PowerUpStock>().AddPowerUpInGoodList(this);
        gameObject.SetActive(false);
    }

    public virtual void Use()
    { }
}