using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

public class BallMovement : MonoBehaviour
{
    [SerializeField] private float _speed = 10f;
    public float Speed
    {
        get => _speed;
        private set => _speed = value;
    }

    [SerializeField] private Transform _ballSpawnPoint;
    public Transform BallSpawnPoint
    {
        get => _ballSpawnPoint;
        private set => _ballSpawnPoint = value;
    }

    private Rigidbody2D _rb;
    private Vector2 _movingDirection;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _movingDirection = Vector3.zero;
        transform.position = BallSpawnPoint.position;
    }

    private void FixedUpdate()
    {
        _rb.velocity = _movingDirection * Speed;
    }

    public void SetBallDirection(Vector2 moveDirection)
    {
        _movingDirection = moveDirection;
    }

    public void FlipVectorVerticaly()
    {
        _movingDirection = new Vector2(_movingDirection.x, -_movingDirection.y).normalized;
    }
    
    public void FlipVectorHorizontaly()
    {
        _movingDirection = new Vector2(-_movingDirection.x, _movingDirection.y).normalized;
    }
    
}