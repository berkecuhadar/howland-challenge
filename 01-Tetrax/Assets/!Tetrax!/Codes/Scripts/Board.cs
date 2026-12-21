using UnityEngine;

public class Board : MonoBehaviour
{
    [SerializeField] private int width = 10;
    [SerializeField] private int height = 20;
    [SerializeField] private GameObject cellPrefab;
    private Transform[,] locked;
    private bool[,] grid;


    private void Awake()
    {
        grid = new bool[width, height];
        locked = new Transform[width, height];
    }
    private void Start()
    {
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Vector2 pos = new Vector2Int(x, y);
                Instantiate(cellPrefab, position: pos, Quaternion.identity, transform);
            }
        }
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
    public void Lock(Vector2Int[] cells, Vector2Int position, Transform[] visuals)
    {
        for (int i = 0; i < cells.Length; i++)
        {
            Vector2Int target = position + cells[i];
            grid[target.x, target.y] = true;
            locked[target.x, target.y] = visuals[i];
            visuals[i].SetParent(transform);
        }
    }
}
