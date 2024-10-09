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
        if (_color.Color != GameManager.Instance.CurrentBallColor.Color)
        {
            AudioManager.Instance.PlaySFX("Impact");
            return;
        }
        
        _health.TakeDamage();
        _animation.UpdateDisplay();
    }

    public void ToggleCollider()
    {
        _collider.enabled = !_collider.enabled;
    }
    
}