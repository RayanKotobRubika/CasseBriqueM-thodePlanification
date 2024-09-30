using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public string powerUpName;

    public virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.GetComponent<RacketMovement>())
        {
            other.GetComponent<PowerUpStock>().AddPowerUpInList(this);

            if (GetType() != PowerUpStock.instance.selectedPowerList.GetType())
            {
                VisualSelectedPowerUp.instance.UpdateText();
            }

            gameObject.SetActive(false);
        }
    }

    public virtual void UsePowerUp()
    {
        Debug.Log("Hi");
    }
}