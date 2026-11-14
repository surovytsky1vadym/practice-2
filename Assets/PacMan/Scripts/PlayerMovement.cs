using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    private Vector2Int currentCell;
    private Vector2Int nextCell;
    private Vector2Int currentDir = Vector2Int.zero;
    private Vector2Int nextDir = Vector2Int.zero;
    private Vector3 startPosition;
    private bool isMoving = false;

    void Start()
    {
        startPosition = transform.position;
        currentCell = MazeData.WorldToCell(transform.position);
        nextCell = currentCell;
        transform.position = MazeData.CellToWorld(currentCell.x, currentCell.y);

        if (GameManager.Instance != null)
            GameManager.Instance.RegisterPlayer(this);
    }

    void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.isPlaying) return;

        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.leftArrowKey.isPressed || kb.aKey.isPressed) nextDir = Vector2Int.left;
            else if (kb.rightArrowKey.isPressed || kb.dKey.isPressed) nextDir = Vector2Int.right;
            else if (kb.upArrowKey.isPressed || kb.wKey.isPressed) nextDir = Vector2Int.up;
            else if (kb.downArrowKey.isPressed || kb.sKey.isPressed) nextDir = Vector2Int.down;
        }

        if (!isMoving)
        {
            if (nextDir != Vector2Int.zero && MazeData.CanMoveFrom(currentCell.x, currentCell.y, nextDir))
            {
                currentDir = nextDir;
                nextCell = MazeData.NextCell(currentCell.x, currentCell.y, currentDir);
                isMoving = true;
            }
            else if (currentDir != Vector2Int.zero && MazeData.CanMoveFrom(currentCell.x, currentCell.y, currentDir))
            {
                nextCell = MazeData.NextCell(currentCell.x, currentCell.y, currentDir);
                isMoving = true;
            }
        }

        if (isMoving)
        {
            Vector3 targetPos = MazeData.CellToWorld(nextCell.x, nextCell.y);
            transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

            if (Vector3.Distance(transform.position, targetPos) < 0.01f)
            {
                transform.position = targetPos;
                currentCell = nextCell;
                isMoving = false;
            }
            else
            {
                // Rotate to face direction
                if (currentDir == Vector2Int.left) transform.rotation = Quaternion.Euler(0, 0, 180);
                else if (currentDir == Vector2Int.right) transform.rotation = Quaternion.Euler(0, 0, 0);
                else if (currentDir == Vector2Int.up) transform.rotation = Quaternion.Euler(0, 0, 90);
                else if (currentDir == Vector2Int.down) transform.rotation = Quaternion.Euler(0, 0, -90);
            }
        }
    }

    public void ResetPosition()
    {
        transform.position = startPosition;
        currentCell = MazeData.WorldToCell(startPosition);
        nextCell = currentCell;
        currentDir = Vector2Int.zero;
        nextDir = Vector2Int.zero;
        isMoving = false;
    }
}
