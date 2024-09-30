using System;
using TMPro;
using UnityEngine;

public class VisualSelectedPowerUp : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI selectedPowerUpText;

    public static VisualSelectedPowerUp instance;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
       // selectedPowerUpText = gameObject.GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        if (Input.GetAxis("Mouse ScrollWheel") > 0)
        {
            PowerUpStock.instance.IncrementPowerUpType();
            UpdateText();
        }
        else if (Input.GetAxis("Mouse ScrollWheel") < 0)
        {
            PowerUpStock.instance.DecrementPowerUpType();
            UpdateText();
        }
    }

    public void UpdateText()
    {
        selectedPowerUpText.text =
            $"PowerUp: {PowerUpStock.instance.selectedPowerUpType}\nNumber: {PowerUpStock.instance.selectedPowerList.Count}";
    }
}