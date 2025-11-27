using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public static PlayerMovement Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogError("There's more than one PlayerMovement! " + transform + " - " + Instance);
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private const float BOUNDS = 7.18f;

    [SerializeField, Range(4f, 20f)] private float moveSpeed;
    [SerializeField] private float differenceFromHitPointMultiplier;

    private Rigidbody2D ballRb;

    private void Update()
    {
        if (GameManager.Instance.IsGameOver()) return;

        Movement();
    }

    private void Movement()
    {
        Vector2 playerPosition = transform.position;
        playerPosition.x = Mathf.Clamp(playerPosition.x + GetInput() * moveSpeed * Time.deltaTime, -BOUNDS, BOUNDS);
        transform.position = playerPosition;
    }

    private float GetInput()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");
        return moveInput;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            if (ballRb == null)
            {
                ballRb = collision.gameObject.GetComponent<Rigidbody2D>();
            }

            Vector3 hitPoint = collision.contacts[0].point;
            Vector3 paddleCenter = new(transform.position.x, transform.position.y);
            float newForce = BallManager.Instance.GetInitialForce();

            ballRb.velocity = Vector2.zero;

            float difference = paddleCenter.x - hitPoint.x;

            if (hitPoint.x < paddleCenter.x)
            {
                ballRb.AddForce(new Vector2(-(Mathf.Abs(difference * differenceFromHitPointMultiplier)), newForce));
            }
            else
            {
                ballRb.AddForce(new Vector2(Mathf.Abs(difference * differenceFromHitPointMultiplier), newForce));
            }
        }
    }
}
