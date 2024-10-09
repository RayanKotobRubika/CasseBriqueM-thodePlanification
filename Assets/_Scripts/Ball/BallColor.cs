using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class BallColor : MonoBehaviour
{
    private ColorType.Color _color;
    public ColorType.Color Color
    {
        get => _color;
        set => _color = value;
    }

    private void Start()
    {
        InitBall();
    }

    private void InitBall()
    {
        Color = (ColorType.Color)Random.Range(0, 4);
    }

    public void UpdateColor()
    {
        Color = GameManager.Instance.CurrentRacketColor.Color;
    }
}
