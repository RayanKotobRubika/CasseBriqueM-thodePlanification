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

    private CircleCollider2D _collider;
    private bool _hasCollided;

    private void Awake()
    {
        _collider = GetComponent<CircleCollider2D>();
        _hasCollided = false;
    }
    
    private void Update()
    {
        _hasCollided = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // GhostPowerUp
        if (!GameManager.Instance.BricksAreEnabled)
            GameManager.Instance.ToggleBricks();
        
        // BottomWall
        if (collision.gameObject == BottomWall)
        {
            GameManager.Instance.CurrentBallMovement.SetBallDirection(Vector3.zero);
            GameManager.Instance.CurrentBallAnimation.KillBall();
        }
        
        // Bricks
        if (collision.gameObject.TryGetComponent(out BrickCollision brick))
            brick.  HandleBallHit();
                
        // Racket
        RacketMovement racketMovement = collision.gameObject.GetComponent<RacketMovement>();
        if (racketMovement != null)
        {
            GameManager.Instance.CurrentBallColor.UpdateColor();
            GameManager.Instance.CurrentBallAnimation.UpdateColor();
            GameManager.Instance.CurrentRacketColor.UpdateRacketColor();
            GameManager.Instance.CurrentBallMovement.SetBallDirection((transform.position - racketMovement.transform.position).normalized);
            return;
        }

        // Double Collision
        if (_hasCollided)
        {
            Debug.Log("_hasCollided");
            return;
        }
        
        // Regular collision
        Vector3 hit = collision.contacts[0].normal;
        float angle = Vector3.Angle(hit, Vector3.up);
        
        if (Mathf.Approximately(angle, 0) || Mathf.Approximately(angle, 180))
        {
            _hasCollided = true;
            GameManager.Instance.CurrentBallMovement.FlipVectorVerticaly();
        }
        else
        {
            _hasCollided = true;
            GameManager.Instance.CurrentBallMovement.FlipVectorHorizontaly();
        }
    }

    public void ToggleCollider()
    {
        _collider.enabled = !_collider.enabled;
    }
}
