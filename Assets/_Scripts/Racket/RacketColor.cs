using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows.Speech;
using Random = UnityEngine.Random;

public class RacketColor : MonoBehaviour
{
    private SpriteRenderer _spriteRenderer;
    
    private ColorType.Color _color;
    public ColorType.Color Color
    {
        get => _color;
        set => _color = value;
    }

    private ColorType.Color _nextColor;
    public ColorType.Color NextColor
    {
        get => _nextColor;
        set => _nextColor = value;
    }

    private Sprite[,] _racketSprites;
    [SerializeField] private Sprite[] _redSprites;
    [SerializeField] private Sprite[] _greenSprites;
    [SerializeField] private Sprite[] _forestSprites;
    [SerializeField] private Sprite[] _greySprites;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _racketSprites = new Sprite[4,4];
    }

    private void Start()
    {
        FillSpritesArray();
        InitRacket();
    }

    private void FillSpritesArray()
    {
        for (int i = 0; i < 4; i++)
        {
            Sprite[] currentArray = new Sprite[4];
            switch (i)
            {
                case 0:
                    currentArray = _redSprites;
                    break;
                case 1:
                    currentArray = _greenSprites;
                    break;
                case 2:
                    currentArray = _forestSprites;
                    break;
                case 3:
                    currentArray = _greySprites;
                    break;
            }
            
            for (int j = 0; j < 4; j++)
            {
                _racketSprites[i, j] = currentArray[j];
            }
        }
    }

    private void InitRacket()
    {
        Color = (ColorType.Color)Random.Range(0, 4);
        NextColor = (ColorType.Color)Random.Range(0, 4);

        UpdateRacketSprite();
    }

    public void UpdateRacketColor()
    {
        Color = NextColor;
        NextColor = (ColorType.Color)Random.Range(0, 4);

        UpdateRacketSprite();
    }

    private void UpdateRacketSprite()
    {
        _spriteRenderer.sprite = _racketSprites[(int)Color, (int)NextColor];
    }
}
