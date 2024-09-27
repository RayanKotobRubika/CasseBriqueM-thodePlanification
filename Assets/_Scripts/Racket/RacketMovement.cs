using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class RacketMovement : MonoBehaviour
{
    public float Radius;
    public Transform RacketZone;
    public Vector2 AreaSize;

    private void Awake()
    {
        transform.localScale = new Vector3(Radius, Radius, 1);
        RacketZone.localScale = new Vector3(AreaSize.x, AreaSize.y, 1);

    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = false;
    }

    private void Update()
    {
        SetPosition();
    }

    private void SetPosition()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
    
        Vector3 racketPos = Vector3.zero;

        racketPos.x = Mathf.Clamp(mousePos.x, RacketZone.position.x - AreaSize.x * 0.5f,
            RacketZone.position.x + AreaSize.x * 0.5f);
    
        racketPos.y = Mathf.Clamp(mousePos.y, RacketZone.position.y - AreaSize.y * 0.5f,
            RacketZone.position.y + AreaSize.y * 0.5f);
    
        racketPos.z = transform.position.z;

        transform.position = racketPos;
    }
}
