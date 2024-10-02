using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallAnimation : MonoBehaviour
{
    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void KillBall()
    {
        GameManager.Instance.CurrentBallCollision.ToggleCollider();
        _animator.SetTrigger("TrDie");
    }

    public void ResetBall()
    {
        GameManager.Instance.HandleBallLoss();
    }

    public void UpdateColor()
    {
        _animator.SetInteger("IColor", (int)GameManager.Instance.CurrentBallColor.Color);
    }
}
