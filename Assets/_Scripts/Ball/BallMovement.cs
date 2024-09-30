using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

public class BallMovement : MonoBehaviour
{
    public float MinY = -5.5f;
    public float Speed = 10f;

    public Transform BallSpawnPoint;

    private Rigidbody2D _rb;

    private Vector2 _movingDirection;

    private bool _hasCollided;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _movingDirection = Vector2.down;
        _hasCollided = false;
    }

    private void Update()
    {
        if (transform.position.y < MinY)
            GameManager.Instance.HandleBallLoss();
        
        _hasCollided = false;
    }

    private void FixedUpdate()
    {
        _rb.velocity = _movingDirection * Speed;
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!GameManager.Instance.BricksAreEnabled)
            GameManager.Instance.ToggleBricks();
        
        if (collision.gameObject.TryGetComponent(out BrickCollision brick))
            collision.gameObject.SetActive(false);
                
        RacketMovement racketMovement = collision.gameObject.GetComponent<RacketMovement>();
        
        if (racketMovement != null)
        {
            _movingDirection = (transform.position - racketMovement.transform.position).normalized;
            return;
        }

        if (_hasCollided)
        {
            Debug.Log("AKHAAAAAA, AKHAAAAAAAA!");
            return;
        }
        
        Vector3 hit = collision.contacts[0].normal;
        float angle = Vector3.Angle(hit, Vector3.up);
        
        if (Mathf.Approximately(angle, 0) || Mathf.Approximately(angle, 180))
        {
            Debug.Log("Vert");
            FlipVectorVerticaly();
            return;
        }
        else
        {
            Debug.Log("Hori");
            FlipVectorHorizontaly();
            return;
        }
    }

    private void FlipVectorVerticaly()
    {
        _movingDirection = new Vector2(_movingDirection.x, -_movingDirection.y).normalized;
        _hasCollided = true;
    }
    
    private void FlipVectorHorizontaly()
    {
        _movingDirection = new Vector2(-_movingDirection.x, _movingDirection.y).normalized;
        _hasCollided = true;
    }

    public void SetBallDirection(Vector2 moveDirection)
    {
        _movingDirection = moveDirection;
    }
    
}