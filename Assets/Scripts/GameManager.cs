using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogError("There's more than one GameManager! " + transform + " - " + Instance);
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    [SerializeField] private GameObject infoPanel;
    [SerializeField] private Transform bricksContainer;
    [SerializeField] private GameObject winScreen;
    [SerializeField] private GameObject loseScreen;
    private int bricksAmount;
    private bool gameStarted;
    private bool infoDisplayed;
    private GameObject currentInfo;

    private bool gameIsOver;

    private void Start()
    {
        Time.timeScale = 1f;

        Brick.OnAnyBrickDestroyed += Brick_OnAnyBrickDestroyed;
    }

    private void Update()
    {
        if (!gameStarted || gameIsOver) return;

        if (Input.GetKeyDown(KeyCode.Space) && infoDisplayed)
        {
            ResumeGameAfterInfo();
        }
    }

    private void Brick_OnAnyBrickDestroyed(object sender, Brick.OnAnyBrickDestroyedEventArgs e)
    {
        Time.timeScale = 0f;
        infoPanel.SetActive(true);
        if (currentInfo != null)
        {
            Destroy(currentInfo);
        }
        currentInfo = Instantiate(e.definitionToInstantiate, infoPanel.transform);

        infoDisplayed = true;
    }

    public bool HasGameStarted()
    {
        return gameStarted;
    }

    public void SetGameStarted(bool newState)
    {
        gameStarted = newState;
    }

    public void ResumeGameAfterInfo()
    {
        Time.timeScale = 1f;
        infoPanel.SetActive(false);
        bricksAmount = bricksContainer.childCount;

        if (currentInfo != null)
        {
            Destroy(currentInfo);
        }

        infoDisplayed = false;

        if (bricksAmount <= 0)
        {
            GameOver();
        }
    }

    public bool IsGameOver()
    {
        return gameIsOver;
    }

    public void GameOver()
    {
        gameIsOver = true;
        Time.timeScale = 0f;

        if (PlayerHealth.Instance.GetHealth() <= 0)
        {
            loseScreen.SetActive(true);
        }
        else
        {
            winScreen.SetActive(true);
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    private void OnDisable()
    {
        Brick.OnAnyBrickDestroyed -= Brick_OnAnyBrickDestroyed;
    }
}
