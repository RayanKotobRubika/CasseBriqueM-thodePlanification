using System;
using UnityEngine;
using UnityEngine.Serialization;

public class BallMovement : MonoBehaviour
{
    public float MinY = -5.5f;
    public float Speed = 10f;

    public Transform BallSpawnPoint;

    private Rigidbody2D _rb;

    private Vector2 _movingDirection;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _movingDirection = Vector2.down;
    }

    private void Update()
    {
        if (transform.position.y < MinY)
            GameManager.Instance.HandleBallLoss();
    }

    private void FixedUpdate()
    {
        _rb.velocity = _movingDirection * Speed;
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        RacketMovement racketMovement = collision.gameObject.GetComponent<RacketMovement>();

        if (!GameManager.Instance.BricksAreEnabled)
            GameManager.Instance.ToggleBricks();
        
        if (racketMovement != null)
        {
            _movingDirection = (transform.position - racketMovement.transform.position).normalized;
            return;
        }
        
        Vector3 hit = collision.contacts[0].normal;
        float angle = Vector3.Angle(hit, Vector3.up);
        
        if(Mathf.Approximately(angle, 90)){
            FlipVectorHorizontaly();
            return;
        }
        else
        {
            FlipVectorVerticaly();
            return;
        }
    }

    private void FlipVectorVerticaly()
    {
        _movingDirection = new Vector2(_movingDirection.x, -_movingDirection.y).normalized;
    }
    
    private void FlipVectorHorizontaly()
    {
        _movingDirection = new Vector2(-_movingDirection.x, _movingDirection.y).normalized;
    }

    public void SetBallDirection(Vector2 moveDirection)
    {
        _movingDirection = moveDirection;
    }
    
}