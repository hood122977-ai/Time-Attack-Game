using UnityEngine;
using UnityEngine.UI;

public class GameTimer : MonoBehaviour
{
    public float timeLimit = 60f;
    private float currentTime;

    public Text timerText;
    public GameObject gameOverPanel;
    public GameObject gameClearPanel;

    private bool isGameOver = false;
    private bool isCleared = false;

    void HandleGameOver()
    {
        isGameOver = true; // 반드시 있어야 함 ❗
        timerText.gameObject.SetActive(false);

        // Game Over 패널 등...
    }

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        currentTime = timeLimit;
        gameOverPanel.SetActive(false);
        gameClearPanel.SetActive(false);
    }

    void Update()
    {
        if (isGameOver || isCleared) return;

        currentTime -= Time.deltaTime;
        currentTime = Mathf.Max(currentTime, 0f);
        timerText.text = " " + Mathf.CeilToInt(currentTime) + "초";

        if (currentTime <= 0f)
        {
            GameOver();
        }
        Debug.Log("타임오버! isGameOver = " + isGameOver);
    }

    public void SetCleared()
    {
        isCleared = true;
        timerText.gameObject.SetActive(false);
        gameClearPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    void GameOver()
    {
        isGameOver = true;
        timerText.gameObject.SetActive(false);
        gameOverPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    public bool IsGameEnded()
    {
        return isGameOver;

    }


}
