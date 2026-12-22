using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
public class Piece : MonoBehaviour
{
    private PieceData PieceData;
    [SerializeField] private Board board;
    [SerializeField] private GameObject cellPrefab;
    [SerializeField] private GameObject ghostPrefab;
    private Vector2Int[] cells;
    private Vector2Int position;
    private Transform[] visuals;
    private Transform[] ghosts;

    [SerializeField] private float repeatDelay = 0.17f;
    [SerializeField] private float repeatRate = 0.05f;
    [SerializeField] private float fallInterval = 0.8f;
    [SerializeField] private float lockDelay = 0.5f;
    private int lockResets = 0;
    [SerializeField] private int maxLockResets = 15;
    private float fallTimer;
    private float lockTimer;
    private float leftTimer;
    private float rightTimer;
    private float downTimer;


    [SerializeField] private Bag bag;

    private Transform[] previews;

    [SerializeField] private Vector2Int previewPosition = new Vector2Int(12, 16);

    public event Action OnGameOver;


    [SerializeField] private CameraShake shake;

    private void Start()
    {
        previews = new Transform[4];
        for (int i = 0; i < 4; i++)
        {
            var p = Instantiate(cellPrefab, transform);
            p.GetComponent<SpriteRenderer>().sortingOrder = 2;
            previews[i] = p.transform;

        }
        ghosts = new Transform[4];
        for (int i = 0; i < ghosts.Length; i++)
        {
            GameObject ghost = Instantiate(ghostPrefab, transform);
            ghost.GetComponent<SpriteRenderer>().sortingOrder = 1;
            ghosts[i] = ghost.transform;

        }
        Spawn();
    }
    private void Update()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            HardDrop();
            return;
        }
        if (Keyboard.current.cKey.wasPressedThisFrame && ScoreManager.Instance.TryUseCharge())
        {
            foreach (var vis in visuals)
            {
                Destroy(vis.gameObject);

            }
            Spawn();
            return;
        }
        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            TryRotate();
        }
        if (ShouldMove(Keyboard.current.rightArrowKey, ref rightTimer))
        {
            if (TryMove(Vector2Int.right))
            {
                AudioManager.Instance.PlaySFX(0);
                if (lockTimer > 0)
                {
                    ResetLockTimer();
                }
            }
        }
        if (ShouldMove(Keyboard.current.leftArrowKey, ref leftTimer))
        {
            if (TryMove(Vector2Int.left))
            {
                AudioManager.Instance.PlaySFX(0);
                if (lockTimer > 0)
                {
                    ResetLockTimer();
                }
            }
        }
        if (ShouldMove(Keyboard.current.downArrowKey, ref downTimer))
        {
            fallTimer = 0f;
            if (TryMove(Vector2Int.down))
            {
                ScoreManager.Instance.AddDrop(1);
            }
        }
        fallTimer += Time.deltaTime;
        if (fallTimer >= fallInterval)
        {
            fallTimer = 0f;
            TryMove(Vector2Int.down);
        }
        if (board.CanPlace(cells, position + Vector2Int.down))
        {
            lockTimer = 0f;
        }
        else
        {
            lockTimer += Time.deltaTime;
            if (lockTimer >= lockDelay)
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
        int[] tries = new[] { 0, -1, 1, -2, 2 };

        foreach (var kick in tries)
        {
            Vector2Int testPos = position + new Vector2Int(kick, 0);
            if (board.CanPlace(rotated, testPos))
            {
                position = testPos;
                cells = rotated;
                UpdateVisuals();
                if (lockTimer > 0f)
                {
                    ResetLockTimer();
                }
                AudioManager.Instance.PlaySFX(1);
                return true;
            }
        }

        return false;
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
        UpdateGhost();
    }
    private void Spawn()
    {
        fallInterval = Mathf.Max(0.08f, 0.8f * Mathf.Pow(0.85f, ScoreManager.Instance.Level - 1));

        lockTimer = 0;
        fallTimer = 0;
        lockResets = 0;
        PieceData = bag.DrawFromBag();
        UpdatePreview();
        cells = PieceData.Offsets;
        position = new Vector2Int(4, 18);
        if (!board.CanPlace(cells, position))
        {
            OnGameOver?.Invoke();
            AudioManager.Instance.PlaySFX(3);
            enabled = false;
            return;
        }
        visuals = new Transform[cells.Length];

        for (int i = 0; i < cells.Length; i++)
        {
            GameObject block = Instantiate(cellPrefab, transform);
            block.GetComponent<SpriteRenderer>().color = PieceData.color;
            block.GetComponent<SpriteRenderer>().sortingOrder = 2;
            visuals[i] = block.transform;
        }

        UpdateVisuals();
    }
    private void LockAndSpawn()
    {
        int cleared = board.Lock(cells, position, visuals);
        AudioManager.Instance.PlaySFX(2);
        if (cleared > 0)
        {
            AudioManager.Instance.PlaySFX(4);
        }
        ScoreManager.Instance.AddLines(cleared);
        Spawn();
    }
    private void HardDrop()
    {
        shake.Shake();
        int i = 0;
        while (TryMove(Vector2Int.down))
        {
            i++;
        }
        ScoreManager.Instance.AddDrop(i * 2);
        
        LockAndSpawn();
    }
    private void UpdateGhost()
    {
        Vector2Int ghostPos = position;
        while (board.CanPlace(cells, ghostPos + Vector2Int.down))
        {
            ghostPos += Vector2Int.down;
        }
        for (int i = 0; i < cells.Length; i++)
        {
            ghosts[i].position = (Vector3Int)(ghostPos + cells[i]);
        }
    }
    private bool ShouldMove(KeyControl key, ref float timer)
    {
        if (key.wasPressedThisFrame)
        {
            timer = repeatDelay;
            return true;
        }

        if (key.isPressed)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                timer += repeatRate;
                return true;
            }
        }

        return false;
    }
    private void ResetLockTimer()
    {
        if (lockResets < maxLockResets)
        {
            lockTimer = 0;
            lockResets++;
        }
    }
    private void UpdatePreview()
    {
        PieceData next = bag.Peek();

        for (int i = 0; i < previews.Length; i++)
        {
            Vector2Int pos = previewPosition + next.Offsets[i];
            previews[i].position = (Vector3Int)pos;
            previews[i].GetComponent<SpriteRenderer>().color = next.color;
        }
    }
}
