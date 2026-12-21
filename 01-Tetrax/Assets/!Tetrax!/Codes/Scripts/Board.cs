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
}
