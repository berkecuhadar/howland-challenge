using System.Collections;
using UnityEngine;

public class Board : MonoBehaviour
{
    [SerializeField] private int width = 10;
    [SerializeField] private int height = 20;
    [SerializeField] private SpriteRenderer flashPrefab;
    private Transform[,] locked;
    private bool[,] grid;


    private void Awake()
    {
        grid = new bool[width, height];
        locked = new Transform[width, height];
    }
    public bool CanPlace(Vector2Int[] cells, Vector2Int position)
    {
        foreach (Vector2Int cell in cells)
        {
            Vector2Int target = position + cell;

            if (target.x < 0 || target.x >= width || target.y < 0 || target.y >= height)
            {
                return false;
            }

            if (grid[target.x, target.y])
            {
                return false;
            }
        }

        return true;
    }
    public int Lock(Vector2Int[] cells, Vector2Int position, Transform[] visuals)
    {
        int clearedRows = 0;
        int minY = height;
        int maxY = 0;
        for (int i = 0; i < cells.Length; i++)
        {
            Vector2Int target = position + cells[i];
            grid[target.x, target.y] = true;
            locked[target.x, target.y] = visuals[i];
            visuals[i].SetParent(transform);
            minY = Mathf.Min(minY, target.y);
            maxY = Mathf.Max(maxY, target.y);
        }
        for (int y = maxY; y >= minY; y--)
        {
            if (TryClear(y))
            {
                clearedRows++;
            }
        }
        return clearedRows;
    }
    private bool IsFullRow(int y)
    {
        for (int i = 0; i < width; i++)
        {
            if (!grid[i, y])
            {
                return false;
            }
        }
        return true;
    }
    private bool TryClear(int y)
    {
        if (IsFullRow(y))
        {
            var f = Instantiate(flashPrefab, new Vector2(4.5f, y), Quaternion.identity);
            f.transform.localScale = new Vector3(width, 1, 1);
            StartCoroutine(Flasing(f));
            for (int i = 0; i < width; i++)
            {
                grid[i, y] = false;
                Destroy(locked[i, y].gameObject);
                locked[i, y] = null;
            }
            ShiftDown(y);
            return true;
        }
        else
        {
            return false;
        }
    }
    private IEnumerator Flasing(SpriteRenderer flash)
    {
        const float duration = 0.15f;
        Color color = flash.color;
        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            color.a = 1f - time / duration;
            flash.color = color;
            yield return null;
        }
        Destroy(flash.gameObject);
    }
    private void ShiftDown(int y)
    {
        int row = y + 1;
        while (row < height)
        {
            for (int i = 0; i < width; i++)
            {
                if (locked[i, row] != null)
                {
                    locked[i, row - 1] = locked[i, row];
                    grid[i, row - 1] = true;
                    locked[i, row] = null;
                    grid[i, row] = false;
                    locked[i, row - 1].position += Vector3.down;
                }
            }
            row++;
        }
    }
}
