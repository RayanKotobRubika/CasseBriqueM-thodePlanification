using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public string powerUpName;
    public virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.GetComponent<Racket>()) // à changer
        {
            other.GetComponent<PowerUpStock>().AddPowerUpInGoodList(this);
            gameObject.SetActive(false);
        }
    }
}