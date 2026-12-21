using UnityEngine;

public class Board : MonoBehaviour
{
    [SerializeField] private int width = 10;
    [SerializeField] private int height = 20;
    [SerializeField] private GameObject cellPrefab;
    private bool[,] grid;
    private void Awake()
    {
        grid = new bool[width, height];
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
}
