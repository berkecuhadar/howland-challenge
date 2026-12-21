using UnityEngine;
using UnityEngine.InputSystem;
public class Piece : MonoBehaviour
{
    public PieceData PieceData;
    [SerializeField] private Board board;
    [SerializeField] private GameObject cellPrefab;
    private Vector2Int[] cells;
    private Vector2Int position;
    private Transform[] visuals;
    [SerializeField] private float fallInterval = 0.8f;
    private float fallTimer;
    [SerializeField] private Bag bag;

    private void Start()
    {
        Spawn();
    }
    private void Update()
    {
        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            TryRotate();
        }
        if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            TryMove(Vector2Int.right);
        }
        if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            TryMove(Vector2Int.left);

        }
        if (Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            fallTimer = 0f;
            bool canDown = TryMove(Vector2Int.down);
            if (!canDown)
            {
                LockAndSpawn();
            }

        }
        fallTimer += Time.deltaTime;
        if (fallTimer >= fallInterval)
        {
            fallTimer = 0f;
            bool canDown = TryMove(Vector2Int.down);
            if (!canDown)
            {
                LockAndSpawn();
            }
        }
    }
    private bool TryRotate()
    {
        if (PieceData.Type == TetraxType.O)
        {
            return false;
        }
        Vector2Int[] rotated = new Vector2Int[cells.Length];

        for (int i = 0; i < cells.Length; i++)
        {
            rotated[i] = new Vector2Int(cells[i].y, -cells[i].x);
        }

        if (!board.CanPlace(rotated, position))
        {
            return false;
        }

        cells = rotated;
        UpdateVisuals();
        return true;
    }
    private bool TryMove(Vector2Int delta)
    {
        Vector2Int newPosition = position + delta;
        if (!board.CanPlace(cells, newPosition))
        {
            return false;
        }
        position = newPosition;
        UpdateVisuals();
        return true;
    }
    private void UpdateVisuals()
    {
        for (int i = 0; i < cells.Length; i++)
        {
            visuals[i].position = (Vector3Int)(position + cells[i]);
        }
    }
    private void Spawn()
    {
        PieceData = bag.DrawFromBag();
        cells = PieceData.Offsets;
        position = new Vector2Int(4, 18);
        if (!board.CanPlace(cells, position))
        {
            Debug.Log("Game Over");
            enabled = false;
            return;
        }
        visuals = new Transform[cells.Length];

        for (int i = 0; i < cells.Length; i++)
        {
            GameObject block = Instantiate(cellPrefab, transform);
            block.GetComponent<SpriteRenderer>().color = PieceData.color;
            block.GetComponent<SpriteRenderer>().sortingOrder = 1;
            visuals[i] = block.transform;
        }

        UpdateVisuals();
    }
    private void LockAndSpawn()
    {
        board.Lock(cells, position, visuals);
        Spawn();
    }
}
