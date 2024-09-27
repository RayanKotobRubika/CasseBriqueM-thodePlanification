using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public string powerUpName;

    public virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.GetComponent<Rigidbody2D>()) //Mettre GetComponent Raquette
        {
            other.GetComponent<PowerUpStock>().AddPowerUpInGoodList(this);
            gameObject.SetActive(false);
        }
    }
}