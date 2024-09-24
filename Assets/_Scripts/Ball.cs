using System;
using UnityEngine;
using UnityEngine.Serialization;

public class Ball : MonoBehaviour
{
    public float MinY = -5.5f;
    public float Speed = 15f;

    public Transform BallSpawnPoint;

    private Rigidbody2D _rb;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.velocity = Vector2.down * 10f;
    }

    private void Update()
    {
        if (transform.position.y < MinY)
        {
            transform.position = BallSpawnPoint.position;
            _rb.velocity = Vector2.down * 10f;
        }
    }

    private void FixedUpdate()
    {
        _rb.velocity = _rb.velocity.normalized * Speed;
    }
}