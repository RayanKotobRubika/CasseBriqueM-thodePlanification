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
        public PowerUpData drop;

        [Tooltip(
            "Plus le weight est grand, plus le power up a de chance d'être drop, le weight peut être une valeur tel que 500, 1000, 2, etc...")]
        public int weight;
    }

    [SerializeField] private List<Drop> table;

    [NonSerialized] private int totalWeight = -1;

    private int TotalWeight
    {
        get
        {
            if (totalWeight == -1)
            {
                CalculateTotalWeight();
            }

            return totalWeight;
        }
    }

    private void CalculateTotalWeight()
    {
        totalWeight = 0;
        for (int i = 0; i < table.Count; i++)
        {
            totalWeight += table[i].weight;
        }
    }

    public PowerUpData GetDrop()
    {
        int roll = Random.Range(0, TotalWeight);

        for (int i = 0; i < table.Count; i++)
        {
            roll -= table[i].weight;
            if (roll < 0)
            {
                return table[i].drop;
            }
        }

        return table[0].drop;
    }
}