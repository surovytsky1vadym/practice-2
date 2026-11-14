using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class HUDManager : MonoBehaviour
{
    public Text scoreText;
    public Text livesText;
    public Text pelletsText;
    public GameObject startPanel;
    public Text countdownText;
    public GameObject resultPanel;
    public Text resultTitleText;
    public Text resultScoreText;

    private float countdownTimer = 4f;
    private bool isCountingDown = false;

    void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged += s => { if (scoreText) scoreText.text = "SCORE: " + s; };
            GameManager.Instance.OnLivesChanged += l => { if (livesText) livesText.text = "LIVES: " + l; };
            GameManager.Instance.OnPelletsChanged += p => { if (pelletsText) pelletsText.text = "PELLETS: " + p; };
            GameManager.Instance.OnGameOver += ShowGameOver;
            GameManager.Instance.OnGameWon += ShowWin;

            // Show initial values immediately
            if (scoreText) scoreText.text = "SCORE: " + GameManager.Instance.score;
            if (livesText) livesText.text = "LIVES: " + GameManager.Instance.lives;
            if (pelletsText) pelletsText.text = "PELLETS: " + GameManager.Instance.pelletsRemaining;
        }
        if (resultPanel) resultPanel.SetActive(false);
        if (startPanel) startPanel.SetActive(true);
        isCountingDown = true;
    }

    void Update()
    {
        if (isCountingDown)
        {
            countdownTimer -= Time.deltaTime;
            if (countdownTimer > 3f) countdownText.text = "3";
            else if (countdownTimer > 2f) countdownText.text = "2";
            else if (countdownTimer > 1f) countdownText.text = "1";
            else if (countdownTimer > 0f) countdownText.text = "GO!";
            else
            {
                startPanel.SetActive(false);
                isCountingDown = false;
                if (GameManager.Instance != null) GameManager.Instance.StartGame();
            }
        }

        // Live score update every frame
        if (GameManager.Instance != null && scoreText != null)
            scoreText.text = "SCORE: " + GameManager.Instance.score;

        if (GameManager.Instance != null && (GameManager.Instance.gameOver || GameManager.Instance.gameWon))
        {
            Keyboard kb = Keyboard.current;
            if (kb != null && kb.rKey.wasPressedThisFrame)
                UnityEngine.SceneManagement.SceneManager.LoadScene(
                    UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }
    }

    void ShowGameOver()
    {
        resultPanel.SetActive(true);
        resultTitleText.text = "GAME OVER";
        resultTitleText.color = Color.red;
        resultScoreText.text = "Final Score: " + GameManager.Instance.score + "\nPress R to Restart";
    }

    void ShowWin()
    {
        resultPanel.SetActive(true);
        resultTitleText.text = "YOU WIN!";
        resultTitleText.color = Color.green;
        resultScoreText.text = "Final Score: " + GameManager.Instance.score + "\nPress R to Restart";
    }
}
