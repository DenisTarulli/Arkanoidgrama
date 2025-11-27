using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallManager : MonoBehaviour
{
    public static BallManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogError("There's more than one BallManager! " + transform + " - " + Instance);
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    [SerializeField] private float ballSpawnOffset;
    [SerializeField] private Ball ballPrefab;
    [SerializeField] private float initialForce = 250f;

    private Ball ball;
    private bool waitingForDeployment;

    private Rigidbody2D ballRb;

    private void Start()
    {
        InitiateBall();
    }

    private void Update()
    {
        if (GameManager.Instance.IsGameOver()) return;

        if (waitingForDeployment)
        {
            Vector3 playerPosition = PlayerMovement.Instance.transform.position;
            Vector3 ballPosition = new(playerPosition.x, playerPosition.y + ballSpawnOffset, 0);
            ball.transform.position = ballPosition;
        }

        if (ballRb == null) return;

        if (Input.GetKeyDown(KeyCode.Space) && waitingForDeployment)
        {
            ballRb.isKinematic = false;
            ballRb.AddForce(new Vector2(0, initialForce));
            GameManager.Instance.SetGameStarted(true);
            waitingForDeployment = false;
        }
    }

    private void InitiateBall()
    {
        Vector3 playerPosition = PlayerMovement.Instance.transform.position;
        Vector3 startingPosition = new(playerPosition.x, playerPosition.y + ballSpawnOffset, 0);
        ball = Instantiate(ballPrefab, startingPosition, Quaternion.identity);
        ballRb = ball.GetComponent<Rigidbody2D>();
        waitingForDeployment = true;
    }
    
    public float GetInitialForce()
    {
        return initialForce;
    }

    public void RestartBall(Ball newBall)
    {
        Destroy(ball.gameObject);
        ball = newBall;

        InitiateBall();

        waitingForDeployment = true;
    }
}
