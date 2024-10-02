using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class BrickCollision : MonoBehaviour
{
    private BrickColor _color;
    public BrickColor Color
    {
        get => _color;
        private set => _color = value;
    }
    
    private BrickHealth _health;
    public BrickHealth Health
    {
        get => _health;
        private set => _health = value;
    }

    private void Awake()
    {
        Color = GetComponent<BrickColor>();
        Health = GetComponent<BrickHealth>();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (!other.gameObject.TryGetComponent(out BallMovement ball)) return;

        Health.TakeDamage();

        // if (lootEnabled)
        // {
        //     GeneratePowerUp();
        // }
    }
    
    #region PowerUp
    
    [SerializeField, Range(0f, 1f)] private float dropRate = 0.5f;
    [SerializeField] private LootTableData lootTableData;
    private GameObject powerUpObject;
    private PowerUpData dropPowerUpData;
    private bool lootEnabled = false;
    
    private void CalculateDropRate()
    {
        var lootChance = Random.Range(0f, 1f);

        lootEnabled = lootChance >= dropRate;
    }

    private void GeneratePowerUp()
    {
        dropPowerUpData = lootTableData.GetDrop();

        Instantiate(dropPowerUpData.powerUpPrefab, transform.position, Quaternion.identity);
    }

    public void DisableColliders()
    {
    }
    
    #endregion

    
}