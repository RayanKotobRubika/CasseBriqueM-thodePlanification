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
        GameManager.Instance.ScoreBrickDamage();
        if (CurrentHealth <= 0)
        {
            AudioManager.Instance.PlaySFX("Explosion");
            KillBrick();
        }
        else
        {
            AudioManager.Instance.PlaySFX("Hurt");
        }
    }

    private void KillBrick()
    {
        GameManager.Instance.ScoreBrickDestroyed();
        GameManager.Instance.RemoveBrickFromList(GetComponent<BrickCollision>());
        GameManager.Instance.HandleEmptyGrid();
        _collision.ToggleCollider();
    }

    public void DisableBrick()
    {
        Destroy(gameObject);
    }
}
