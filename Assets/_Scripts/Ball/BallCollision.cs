using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Vector2 = System.Numerics.Vector2;

public class BallCollision : MonoBehaviour
{
    [SerializeField] private GameObject _bottomWall;
    public GameObject BottomWall
    {
        get => _bottomWall;
        private set => _bottomWall = value;
    }

    private BoxCollider2D _collider;

    private RacketMovement _racketMovement;

    private CollisionTypes _collisionType = CollisionTypes.None;
    private enum CollisionTypes
    {
        None,
        BottomWall,
        Racket,
        Vertical,
        Horizontal
    }

    private void Awake()
    {
        _collider = GetComponent<BoxCollider2D>();
        _racketMovement = null;
    }
    
    private void Update()
    {
        Debug.Log(_collisionType);
        switch (_collisionType)
        {
            case CollisionTypes.None:
                break;
            
            case CollisionTypes.BottomWall:
                GameManager.Instance.CurrentBallMovement.SetBallDirection(Vector3.zero);
                GameManager.Instance.CurrentBallAnimation.KillBall();
                break;
            
            case CollisionTypes.Racket:
                GameManager.Instance.CurrentBallColor.UpdateColor();
                GameManager.Instance.CurrentBallAnimation.UpdateColor();
                GameManager.Instance.CurrentRacketColor.UpdateRacketColor();
                GameManager.Instance.CurrentBallMovement.SetBallDirection((transform.position - _racketMovement.transform.position).normalized);
                _racketMovement = null;
                break;
            
            case CollisionTypes.Vertical:
                GameManager.Instance.CurrentBallMovement.FlipVectorVerticaly();
                break;
            
            case CollisionTypes.Horizontal:
                GameManager.Instance.CurrentBallMovement.FlipVectorHorizontaly();
                break;
        }
        _collisionType = CollisionTypes.None;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // BottomWall
        if (collision.gameObject == BottomWall)
        {
            _collisionType = CollisionTypes.BottomWall;
            return;
        }
        
        // Bricks
        if (collision.gameObject.TryGetComponent(out BrickCollision brick))
            brick.HandleBallHit();
                
        // Racket
        RacketMovement racketMovement = collision.gameObject.GetComponent<RacketMovement>();
        if (racketMovement != null)
        {
            _racketMovement = racketMovement;
            _collisionType = CollisionTypes.Racket;
            return;
        }

        // Regular collision
        Vector3 hit = collision.contacts[0].normal;
        float angle = Vector3.Angle(hit, Vector3.up);
        
        if (Mathf.Approximately(angle, 0) || Mathf.Approximately(angle, 180))
        {
            _collisionType = CollisionTypes.Vertical;
        }
        else
        {
            _collisionType = CollisionTypes.Horizontal;
        }
    }

    public void ToggleCollider()
    {
        _collider.enabled = !_collider.enabled;
    }
}
