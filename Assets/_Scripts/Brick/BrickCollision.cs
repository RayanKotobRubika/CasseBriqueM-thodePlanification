using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class BrickCollision : MonoBehaviour
{
    private BoxCollider2D _collider;
    
    private BrickColor _color;
    private BrickHealth _health;
    private BrickAnimation _animation;

    private void Awake()
    {
        _collider = GetComponent<BoxCollider2D>();
        
        _color = GetComponent<BrickColor>();
        _health = GetComponent<BrickHealth>();
        _animation = GetComponent<BrickAnimation>();
    }

    public void HandleBallHit()
    {
        if (_color.Color != GameManager.Instance.CurrentBallColor.Color) return;
        Debug.Log("feur");
        _health.TakeDamage();
        _animation.UpdateDisplay();
    }

    public void ToggleCollider()
    {
        _collider.enabled = !_collider.enabled;
    }
    
    #region PowerUp
    
    // [SerializeField, Range(0f, 1f)] private float dropRate = 0.5f;
    // [SerializeField] private LootTableData lootTableData;
    // private GameObject powerUpObject;
    // private PowerUpData dropPowerUpData;
    // private bool lootEnabled = false;
    //
    // private void CalculateDropRate()
    // {
    //     var lootChance = Random.Range(0f, 1f);
    //
    //     lootEnabled = lootChance >= dropRate;
    // }
    //
    // private void GeneratePowerUp()
    // {
    //     dropPowerUpData = lootTableData.GetDrop();
    //
    //     Instantiate(dropPowerUpData.powerUpPrefab, transform.position, Quaternion.identity);
    // }
    //
    // public void DisableColliders()
    // {
    // }
    
    #endregion

    
}