using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BrickAnimation : MonoBehaviour
{
    private Animator _animator;
    private BrickHealth _health;

    private void Awake()
    {
        _health = GetComponent<BrickHealth>();
        _animator = GetComponent<Animator>();
    }

    public void UpdateHealth()
    {
        _animator.SetInteger("IHealth", _health.CurrentHealth);
    }
}
