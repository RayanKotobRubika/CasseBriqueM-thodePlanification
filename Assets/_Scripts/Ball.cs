using System;
using UnityEngine;
using UnityEngine.Serialization;

public class Ball : MonoBehaviour
{
    public float MinY = -5.5f;
    public float Speed = 10f;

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
    
    // void OnCollisionEnter(Collision col)
    // {
    //     if (col.gameObject.tag.Equals("Wall"))
    //     {    
    //         Vector3 hit = col.contacts[0].normal;
    //         Debug.Log(hit);
    //         float angle = Vector3.Angle(hit, Vector3.up);
    //
    //         if (Mathf.Approximately(angle, 0))
    //         {
    //             //Down
    //             Debug.Log("Down");
    //         }
    //         if(Mathf.Approximately(angle, 180))
    //         {
    //             //Up
    //             Debug.Log("Up");
    //         }
    //         if(Mathf.Approximately(angle, 90)){
    //             // Sides
    //             Vector3 cross = Vector3.Cross(Vector3.forward, hit);
    //             if (cross.y > 0)
    //             { // left side of the player
    //                 Debug.Log("Left");
    //             }
    //             else
    //             { // right side of the player
    //                 Debug.Log("Right");
    //             }
    //         }
    //     }
    // }
    
    
}