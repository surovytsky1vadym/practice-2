using UnityEngine;
using System.Collections.Generic;

public class GhostAI : MonoBehaviour
{
    public float speed = 4f;
    public float vulnerableDuration = 7f;

    private bool isVulnerable = false;
    public bool IsVulnerable => isVulnerable;
    private float vulnerableTimer = 0f;
    private SpriteRenderer sr;
    private Color normalColor;
    private Color vulnerableColor = new Color(0.2f, 0.2f, 1f);

    private Vector2Int currentCell;
    private Vector2Int nextCell;
    private Vector2Int currentDir = Vector2Int.right;
    private Vector3 startPosition;
    private bool isMoving = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) normalColor = sr.color;

        startPosition = transform.position;
        currentCell = MazeData.WorldToCell(transform.position);
        nextCell = currentCell;
        transform.position = MazeData.CellToWorld(currentCell.x, currentCell.y);

        if (GameManager.Instance != null)
            GameManager.Instance.RegisterGhost(this);
    }

    void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.isPlaying) return;

        if (isVulnerable)
        {
            vulnerableTimer -= Time.deltaTime;
            if (vulnerableTimer <= 0f) SetVulnerable(false);
        }

        if (!isMoving)
        {
            ChooseNextDirection();
        }
        else
        {
            Vector3 targetPos = MazeData.CellToWorld(nextCell.x, nextCell.y);
            transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

            if (Vector3.Distance(transform.position, targetPos) < 0.01f)
            {
                transform.position = targetPos;
                currentCell = nextCell;
                isMoving = false;
            }
        }
    }

    void ChooseNextDirection()
    {
        Vector2Int[] dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        List<Vector2Int> validDirs = new List<Vector2Int>();

        foreach (var dir in dirs)
        {
            if (dir == -currentDir && currentDir != Vector2Int.zero) continue;
            if (MazeData.CanMoveFrom(currentCell.x, currentCell.y, dir))
                validDirs.Add(dir);
        }

        if (validDirs.Count > 0)
            currentDir = validDirs[Random.Range(0, validDirs.Count)];
        else if (MazeData.CanMoveFrom(currentCell.x, currentCell.y, -currentDir))
            currentDir = -currentDir;
        else
            currentDir = Vector2Int.zero;

        if (currentDir != Vector2Int.zero)
        {
            nextCell = MazeData.NextCell(currentCell.x, currentCell.y, currentDir);
            isMoving = true;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "Player")
        {
            if (isVulnerable)
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.AddScore(200);
                    ResetPosition();
                }
            }
            else
            {
                if (GameManager.Instance != null)
                    GameManager.Instance.PlayerHit();
            }
        }
    }

    public void SetVulnerable(bool vulnerable)
    {
        isVulnerable = vulnerable;
        if (sr != null) sr.color = vulnerable ? vulnerableColor : normalColor;
        if (vulnerable) vulnerableTimer = vulnerableDuration;
    }

    public void ResetPosition()
    {
        transform.position = startPosition;
        currentCell = MazeData.WorldToCell(startPosition);
        nextCell = currentCell;
        currentDir = Vector2Int.right;
        isMoving = false;
        SetVulnerable(false);
    }
}
