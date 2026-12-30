using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] float gameDuration = 60f;
    [SerializeField] GameObject gameOverUI;
    [SerializeField] GameObject newGameUI;
    [SerializeField] Button newGameButton;
    [SerializeField] Button restartGameButton;
    [SerializeField] TMP_Text scoreCardText;
    [SerializeField] ScoreCount scoreCountObj;
    [SerializeField] TMP_Text timerText;

    private float elapsedTime = 0f;
    public static GameManager Instance { get; private set; }

    public bool IsGameOver { get; private set; } = false;
    public bool GameStarted { get; private set; } = false;

    public Action OnGameStart;
    public Action OnGameOver;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
    }

    private void Update()
    {
        if (!GameStarted) return;
        if(IsGameOver) return;

        elapsedTime += Time.deltaTime;
        timerText.text = $"{Mathf.Clamp(gameDuration - elapsedTime, 0f, gameDuration):F2}";

        if (elapsedTime >= gameDuration)
        {
            EndGame();
        }
    }

    [ContextMenu("End Game")]
    private void EndGame()
    {
        Debug.Log("Game Over!");
        IsGameOver = true;
        gameOverUI.SetActive(true);
        OnGameOver?.Invoke();

        string text = $"Game Over!\nYour Score: ";
        foreach(var obj in ScoreCount.objectsInside)
        {
            text += $"{obj.name}\n ";
        }
        scoreCardText.text = $"{text}";
    }

    [ContextMenu("Start New Game")]
    public void StartNewGame()
    {
        GameStarted = true;
        newGameUI.SetActive(false);
        OnGameStart?.Invoke();
    }

    [ContextMenu("Restart Game")]
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
