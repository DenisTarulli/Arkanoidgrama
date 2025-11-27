using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Brick")) return;

        if (collision.gameObject.TryGetComponent(out Brick brick))
        {
            brick.DestroyBrick();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerHealth.Instance.TakeDamage();
        BallManager.Instance.RestartBall(this);
    }
}
