using UnityEngine;
using System.Collections.Generic;

public class SnakeGameManager : MonoBehaviour
{
    public static SnakeGameManager Instance;

    public GameObject segmentPrefab;
    public GameObject foodPrefab;
    public GameObject wallPrefab;
    public int gridSize = 20;
    private Vector2Int gridOffset;

    private List<Transform> snakeSegments = new List<Transform>();
    private Vector2Int currentDirection = Vector2Int.right;
    private Vector2Int nextDirection = Vector2Int.right;

    private Transform food;
    private bool isGameRunning = true;
    private float moveTimer;
    public float moveInterval = 0.2f;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        gridOffset = new Vector2Int(-gridSize / 2, -gridSize / 2);
        InitializeSnake();
        SpawnFood();
        CreateWalls();
    }

    void Update()
    {
        if (!isGameRunning) return;

        HandleInput();
        UpdateGame();
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.W) && currentDirection != Vector2Int.down)
            nextDirection = Vector2Int.up;
        else if (Input.GetKeyDown(KeyCode.S) && currentDirection != Vector2Int.up)
            nextDirection = Vector2Int.down;
        else if (Input.GetKeyDown(KeyCode.A) && currentDirection != Vector2Int.right)
            nextDirection = Vector2Int.left;
        else if (Input.GetKeyDown(KeyCode.D) && currentDirection != Vector2Int.left)
            nextDirection = Vector2Int.right;
    }

    void UpdateGame()
    {
        moveTimer += Time.deltaTime;
        if (moveTimer >= moveInterval)
        {
            moveTimer = 0f;
            MoveSnake();
        }
    }

    void InitializeSnake()
    {
        foreach (Transform segment in snakeSegments)
        {
            if (segment != null) Destroy(segment.gameObject);
        }
        snakeSegments.Clear();

        // 使用网格坐标初始化蛇，然后在GrowSnake中转换为世界坐标
        for (int i = 0; i < 3; i++)
        {
            Vector2Int segmentPosition = new Vector2Int(5 - i, 10); // 这是网格坐标
            GrowSnake(segmentPosition);
        }

        currentDirection = Vector2Int.right;
        nextDirection = Vector2Int.right;
        isGameRunning = true;
    }

    void CreateWalls()
    {
        for (int x = -1; x <= gridSize; x++)
        {
            CreateSingleWall(new Vector2Int(x, -1));
            CreateSingleWall(new Vector2Int(x, gridSize));
        }

        for (int y = 0; y < gridSize; y++)
        {
            CreateSingleWall(new Vector2Int(-1, y));
            CreateSingleWall(new Vector2Int(gridSize, y));
        }
    }

    void CreateSingleWall(Vector2Int gridPosition)
    {
        GameObject wall = Instantiate(wallPrefab);
        // 墙的位置：网格坐标 + 偏移量 = 世界坐标
        wall.transform.position = new Vector3(gridPosition.x + gridOffset.x, gridPosition.y + gridOffset.y, 0);
        wall.name = "Wall";
    }

    void MoveSnake()
    {
        currentDirection = nextDirection;

        // 关键修改：使用网格坐标计算新头部位置
        Vector2Int newHeadGridPosition = GetHeadGridPosition() + currentDirection;

        // 检查碰撞（使用网格坐标）
        if (CheckCollision(newHeadGridPosition))
        {
            GameOver();
            return;
        }

        // 移动蛇身
        for (int i = snakeSegments.Count - 1; i > 0; i--)
        {
            snakeSegments[i].position = snakeSegments[i - 1].position;
        }

        // 移动头部：将网格坐标转换为世界坐标
        Transform head = snakeSegments[0];
        Vector3 newHeadWorldPosition = new Vector3(
            newHeadGridPosition.x + gridOffset.x,
            newHeadGridPosition.y + gridOffset.y,
            0
        );
        head.position = newHeadWorldPosition;

        // 检查是否吃到食物（使用网格坐标比较）
        if (newHeadGridPosition == GetFoodGridPosition())
        {
            EatFood();
        }
    }

    void GrowSnake(Vector2Int gridPosition)
    {
        GameObject newSegment = Instantiate(segmentPrefab);
        // 将网格坐标转换为世界坐标
        newSegment.transform.position = new Vector3(
            gridPosition.x + gridOffset.x,
            gridPosition.y + gridOffset.y,
            0
        );

        if (snakeSegments.Count == 0)
        {
            newSegment.GetComponent<SpriteRenderer>().color = Color.blue;
        }

        snakeSegments.Add(newSegment.transform);
    }

    void SpawnFood()
    {
        Vector2Int foodGridPosition;
        do
        {
            foodGridPosition = new Vector2Int(
                Random.Range(0, gridSize),
                Random.Range(0, gridSize)
            );
        } while (CheckPositionOccupied(foodGridPosition));

        if (food != null) Destroy(food.gameObject);
        food = Instantiate(foodPrefab).transform;
        // 将食物网格坐标转换为世界坐标
        food.position = new Vector3(
            foodGridPosition.x + gridOffset.x,
            foodGridPosition.y + gridOffset.y,
            0
        );
    }

    void EatFood()
    {
        // 获取蛇尾的网格坐标（不是世界坐标！）
        Vector2Int tailGridPosition = GetTailGridPosition();
        GrowSnake(tailGridPosition);
        SpawnFood();
    }

    void GameOver()
    {
        isGameRunning = false;
        Debug.Log("游戏结束！最终长度: " + snakeSegments.Count);
    }

    // ========== 辅助方法 ==========

    // 关键修改：现在返回的是网格坐标，不是世界坐标！
    Vector2Int GetHeadGridPosition()
    {
        Vector3 worldPos = snakeSegments[0].position;
        return new Vector2Int(
            Mathf.RoundToInt(worldPos.x - gridOffset.x),
            Mathf.RoundToInt(worldPos.y - gridOffset.y)
        );
    }

    // 关键修改：现在返回的是网格坐标，不是世界坐标！
    Vector2Int GetTailGridPosition()
    {
        Vector3 worldPos = snakeSegments[snakeSegments.Count - 1].position;
        return new Vector2Int(
            Mathf.RoundToInt(worldPos.x - gridOffset.x),
            Mathf.RoundToInt(worldPos.y - gridOffset.y)
        );
    }

    // 关键修改：现在返回的是网格坐标，不是世界坐标！
    Vector2Int GetFoodGridPosition()
    {
        Vector3 worldPos = food.position;
        return new Vector2Int(
            Mathf.RoundToInt(worldPos.x - gridOffset.x),
            Mathf.RoundToInt(worldPos.y - gridOffset.y)
        );
    }

    bool CheckCollision(Vector2Int gridPosition)
    {
        // 检查边界碰撞（使用网格坐标）
        if (gridPosition.x < 0 || gridPosition.x >= gridSize ||
            gridPosition.y < 0 || gridPosition.y >= gridSize)
        {
            Debug.Log($"撞墙！位置: {gridPosition}");
            return true;
        }

        // 检查与自身碰撞（使用网格坐标）
        for (int i = 1; i < snakeSegments.Count; i++)
        {
            Vector3 segmentWorldPos = snakeSegments[i].position;
            Vector2Int segmentGridPos = new Vector2Int(
                Mathf.RoundToInt(segmentWorldPos.x - gridOffset.x),
                Mathf.RoundToInt(segmentWorldPos.y - gridOffset.y)
            );
            if (gridPosition == segmentGridPos)
            {
                Debug.Log($"撞到自己！位置: {gridPosition}");
                return true;
            }
        }

        return false;
    }

    bool CheckPositionOccupied(Vector2Int gridPosition)
    {
        foreach (Transform segment in snakeSegments)
        {
            Vector3 segmentWorldPos = segment.position;
            Vector2Int segmentGridPos = new Vector2Int(
                Mathf.RoundToInt(segmentWorldPos.x - gridOffset.x),
                Mathf.RoundToInt(segmentWorldPos.y - gridOffset.y)
            );
            if (gridPosition == segmentGridPos) return true;
        }
        return false;
    }
}