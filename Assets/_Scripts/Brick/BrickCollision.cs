using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class BrickCollision : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] private float dropRate = 0.5f;

    [SerializeField] private LootTableData lootTableData;

    private GameObject powerUpObject;

    private PowerUpData dropPowerUpData;

    private bool lootEnabled = false;

    private Collider2D brickCollider2D;

    private void Awake()
    {
        brickCollider2D = GetComponent<Collider2D>();
    }

    private void Start()
    {
        CalculateDropRate();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (!other.gameObject.TryGetComponent(out BallMovement ball)) return;
        gameObject.SetActive(false);

        if (lootEnabled)
        {
            GeneratePowerUp();
        }
    }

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

    public void DisableColliders(bool isEnabled)
    {
        brickCollider2D.enabled = isEnabled;
    }
}