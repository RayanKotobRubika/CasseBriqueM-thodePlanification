using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

[CreateAssetMenu(menuName = "LootTableData")]
public class LootTableData : ScriptableObject
{
    [Serializable]
    public class Drop
    {
        public PowerUpData powerUpData;

        [Tooltip(
            "Plus le weight est grand, plus le power up a de chance d'être drop, le weight est un float tel que 500 / 1000 / 2,2345929 / etc...")]
        public float weight;
    }

    [SerializeField] private List<Drop> table;

    [SerializeField] private float totalWeight;

    private float TotalWeight
    {
        get
        {
            CalculateTotalWeight();

            return totalWeight;
        }
    }

    private void CalculateTotalWeight()
    {
        totalWeight = 0f;
        foreach (var drop in table)
        {
            totalWeight += drop.weight;
        }
    }

    public PowerUpData GetDrop()
    {
        float randomNumber = Random.Range(0, TotalWeight);

        float currentProbability = 0;

        foreach (var drop in table)
        {
            currentProbability += drop.weight;

            if (currentProbability > randomNumber)
            {
                return drop.powerUpData;
            }
        }

        return table[0].powerUpData;
    }
}