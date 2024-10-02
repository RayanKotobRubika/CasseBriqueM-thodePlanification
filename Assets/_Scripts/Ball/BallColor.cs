using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallColor : MonoBehaviour
{
    private ColorType.Color _color;
    public ColorType.Color Color
    {
        get => _color;
        set => _color = value;
    }
}
