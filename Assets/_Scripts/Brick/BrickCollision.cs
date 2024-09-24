using UnityEngine;
using Random = UnityEngine.Random;

public class BrickCollision : MonoBehaviour
{
    [SerializeField] private float dropRate = 50f;

    [SerializeField] private LootTableData lootTableData;

    private GameObject powerUpObject;

    private PowerUpData dropPowerUpData;

    private bool lootEnabled = false;

    private void Start()
    {
        CalculateDropRate();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.GetComponent<Rigidbody2D>() && lootEnabled)
        {
            GeneratePowerUp();

            gameObject.SetActive(false); //ou destroy à voir
        }
    }

    [ContextMenu("Test drop rate")]
    private void CalculateDropRate()
    {
        float lootChance = Random.Range(0f, 100f);

        if (lootChance <= dropRate)
        {
            lootEnabled = true;
        }
        else
        {
            lootEnabled = false;
        }
    }

    private void GeneratePowerUp()
    {
        dropPowerUpData = lootTableData.GetDrop();

        powerUpObject = dropPowerUpData.powerUpPrefab;

        Instantiate(powerUpObject, transform.position, Quaternion.identity);
    }
}