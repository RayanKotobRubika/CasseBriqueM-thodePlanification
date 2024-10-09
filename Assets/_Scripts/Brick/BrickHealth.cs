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
    public int CurrentHealth
    {
        get => _currentHealth;
        set => _currentHealth = value;
    }

    private BrickCollision _collision;

    private void Awake()
    {
        CurrentHealth = MaxHealth;
        _collision = GetComponent<BrickCollision>();
    }

    public void TakeDamage()
    {
        CurrentHealth--;
        if (CurrentHealth <= 0)
            KillBrick();
    }

    private void KillBrick()
    {
        _collision.ToggleCollider();
    }

    public void DisableBrick()
    {
        Destroy(gameObject);
    }
}
