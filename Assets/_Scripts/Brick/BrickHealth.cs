using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrickHealth : MonoBehaviour
{
    [SerializeField] private int _maxHealth;
    public int MaxHealth
    {
        get => _maxHealth;
        set => _maxHealth = value;
    }

    private int _currentHealth;

    private void Awake()
    {
        _currentHealth = MaxHealth;
    }

    public void TakeDamage()
    {
        _currentHealth--;
        if (_currentHealth <= 0)
            KillBrick();
            
    }

    private void KillBrick()
    {
        // TODO : KILL BRIKC LOGIC
    }
}
