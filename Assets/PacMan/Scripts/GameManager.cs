using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int score = 0;
    public int lives = 3;
    public int pelletsRemaining = 0;
    public bool gameOver = false;
    public bool gameWon = false;
    public bool isPlaying = false;

    public System.Action<int> OnScoreChanged;
    public System.Action<int> OnLivesChanged;
    public System.Action<int> OnPelletsChanged;
    public System.Action OnGameOver;
    public System.Action OnGameWon;

    private PlayerMovement player;
    private List<GhostAI> ghosts = new List<GhostAI>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void RegisterPlayer(PlayerMovement p) => player = p;
    public void RegisterGhost(GhostAI g) => ghosts.Add(g);

    public void RegisterPellet()
    {
        pelletsRemaining++;
        OnPelletsChanged?.Invoke(pelletsRemaining);
    }

    public void AddScore(int amount)
    {
        score += amount;
        OnScoreChanged?.Invoke(score);
    }

    public void PelletCollected(bool isPowerPellet)
    {
        AddScore(isPowerPellet ? 50 : 10);
        pelletsRemaining--;
        OnPelletsChanged?.Invoke(pelletsRemaining);

        if (isPowerPellet)
        {
            foreach (var ghost in ghosts)
                ghost.SetVulnerable(true);
        }

        if (pelletsRemaining <= 0)
        {
            gameWon = true;
            isPlaying = false;
            OnGameWon?.Invoke();
        }
    }

    public void PlayerHit()
    {
        if (gameOver || gameWon || !isPlaying) return;
        lives--;
        OnLivesChanged?.Invoke(lives);

        if (lives <= 0)
        {
            gameOver = true;
            isPlaying = false;
            OnGameOver?.Invoke();
        }
        else
        {
            if (player != null) player.ResetPosition();
            foreach (var ghost in ghosts) ghost.ResetPosition();
        }
    }

    public void StartGame() { isPlaying = true; }
}
