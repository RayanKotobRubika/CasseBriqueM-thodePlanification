using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Random = UnityEngine.Random;

public class GridManager : MonoBehaviour
{
    public Transform GridCenter;
    public BrickCollision BrickPrefab;
    public Vector2 BrickSpacing;

    private void Start()
    {
        GenerateRandomGrid();
    }

    public void GenerateRandomGrid()
    {
        BrickCollision[,] grid = new BrickCollision[8, 5];

        for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                CreateBrick(i, j);
            }
        }
    }

    private void CreateBrick(int x, int y)
    {
        Vector2 brickSize = BrickPrefab.gameObject.GetComponent<BoxCollider2D>().size;
        Vector2 pos = new Vector2(GridCenter.position.x + (-4f + x) * brickSize.x + (-3.5f + x) * BrickSpacing.x,
            GridCenter.position.y + (2f - y) * brickSize.y + (2f - y) * BrickSpacing.y);
        
        BrickCollision brick = Instantiate(BrickPrefab, pos, Quaternion.identity);
        
        brick.Health.MaxHealth = 3;

        int number = Random.Range(0, 4);
        
        brick.Color.Color = number switch
        {
            0 => ColorType.Color.Forest,
            1 => ColorType.Color.Green,
            2 => ColorType.Color.Grey,
            3 => ColorType.Color.Red,
            _ => brick.Color.Color
        };

        GameManager.Instance.Bricks[x, y] = brick;
    }
}