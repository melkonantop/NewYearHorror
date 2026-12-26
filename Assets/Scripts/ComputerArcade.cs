using System.Collections.Generic;
using UnityEngine;

public class ComputerArcade : MonoBehaviour
{
    private const int Width = 16;
    private const int Height = 12;
    private readonly List<Vector2Int> snake = new List<Vector2Int>();
    private Vector2Int direction = Vector2Int.right;
    private Vector2Int food;
    private float tick;
    private float tickRate = 0.16f;
    private bool open;
    private bool gameOver;
    private int score;

    void Start()
    {
        Interactable item = GetComponent<Interactable>();
        if (item == null) item = gameObject.AddComponent<Interactable>();
        item.prompt = "E — поиграть на компьютере";
        item.onInteract.AddListener(OpenGame);
        ResetGame();
    }

    void OpenGame()
    {
        open = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        if (!open) return;
        if (Input.GetKeyDown(KeyCode.Escape)) CloseGame();
        if (gameOver && Input.GetKeyDown(KeyCode.Return)) ResetGame();

        if (Input.GetKeyDown(KeyCode.UpArrow) && direction != Vector2Int.down) direction = Vector2Int.up;
        if (Input.GetKeyDown(KeyCode.DownArrow) && direction != Vector2Int.up) direction = Vector2Int.down;
        if (Input.GetKeyDown(KeyCode.LeftArrow) && direction != Vector2Int.right) direction = Vector2Int.left;
        if (Input.GetKeyDown(KeyCode.RightArrow) && direction != Vector2Int.left) direction = Vector2Int.right;

        tick += Time.deltaTime;
        if (!gameOver && tick >= tickRate)
        {
            tick = 0f;
            StepGame();
        }
    }

    void ResetGame()
    {
        snake.Clear();
        snake.Add(new Vector2Int(5, 5));
        snake.Add(new Vector2Int(4, 5));
        snake.Add(new Vector2Int(3, 5));
        direction = Vector2Int.right;
        score = 0;
        gameOver = false;
        PlaceFood();
    }

    void StepGame()
    {
        Vector2Int next = snake[0] + direction;
        if (next.x < 0 || next.x >= Width || next.y < 0 || next.y >= Height || snake.Contains(next))
        {
            gameOver = true;
            return;
        }

        snake.Insert(0, next);
        if (next == food)
        {
            score += 10;
            PlaceFood();
        }
        else snake.RemoveAt(snake.Count - 1);
    }

    void PlaceFood()
    {
        do
        {
            food = new Vector2Int(Random.Range(0, Width), Random.Range(0, Height));
        }
        while (snake.Contains(food));
    }

    void CloseGame()
    {
        open = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnGUI()
    {
        if (!open) return;
        GUI.Box(new Rect(Screen.width / 2 - 270, Screen.height / 2 - 245, 540, 490), "НОВОГОДНЯЯ ЗМЕЙКА");
        GUI.Label(new Rect(Screen.width / 2 - 235, Screen.height / 2 - 210, 250, 28), "Счёт: " + score);
        int cell = 25;
        float left = Screen.width / 2 - Width * cell / 2;
        float top = Screen.height / 2 - Height * cell / 2 - 5;
        GUI.Box(new Rect(left - 4, top - 4, Width * cell + 8, Height * cell + 8), "");
        GUI.color = new Color(0.9f, 0.25f, 0.2f);
        GUI.DrawTexture(new Rect(left + food.x * cell, top + (Height - 1 - food.y) * cell, cell - 2, cell - 2), Texture2D.whiteTexture);
        GUI.color = new Color(0.25f, 0.85f, 0.4f);
        foreach (Vector2Int part in snake)
            GUI.DrawTexture(new Rect(left + part.x * cell, top + (Height - 1 - part.y) * cell, cell - 2, cell - 2), Texture2D.whiteTexture);
        GUI.color = Color.white;

        if (gameOver)
            GUI.Label(new Rect(Screen.width / 2 - 90, top + Height * cell + 12, 220, 30), "Игра окончена — Enter");
        GUI.Label(new Rect(Screen.width / 2 - 240, top + Height * cell + 12, 140, 30), "Стрелки — ходить");
        if (GUI.Button(new Rect(Screen.width / 2 + 125, Screen.height / 2 + 205, 120, 32), "Закрыть"))
            CloseGame();
    }
}
