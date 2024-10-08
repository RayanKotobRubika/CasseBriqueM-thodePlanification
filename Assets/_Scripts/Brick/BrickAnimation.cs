using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BrickAnimation : MonoBehaviour
{
    private Animator _animator;
    private BrickHealth _health;
    private BrickColor _color;

    private void Awake()
    {
        _health = GetComponent<BrickHealth>();
        _animator = GetComponent<Animator>();
        _color = GetComponent<BrickColor>();
    }

    private void Start()
    {
        UpdateDisplay();
    }

    public void UpdateDisplay()
    {
        _animator.SetInteger("IColor", (int)_color.Color);
        _animator.SetInteger("IHealth", _health.CurrentHealth);
    }
}
