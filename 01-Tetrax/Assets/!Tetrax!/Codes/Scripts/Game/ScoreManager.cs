using System;
using UnityEngine;
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    public event Action<int> OnScoreChanged;
    public event Action<int> OnLinesChanged;
    public event Action<int> OnLevelChanged;
    public event Action<int> OnChargeChanged;


    private int score;
    private int level = 1;
    private int lines;
    private int charge;

    public int Charge
    {
        get { return charge; }
        private set
        {
            charge = value;
            OnChargeChanged?.Invoke(charge);
        }
    }

    public int Level
    {
        get { return level; }
        private set
        {
            level = value;
            OnLevelChanged?.Invoke(level);
        }
    }
    public int Score
    {
        get { return score; }
        private set
        {
            score = value;
            OnScoreChanged?.Invoke(score);
        }
    }
    public int Lines
    {
        get { return lines; }
        private set
        {
            lines = value;
            OnLinesChanged?.Invoke(lines);
        }
    }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    public void AddLines(int count)
    {
        if (count == 0 || count >= 5)
        {
            return;
        }

        int[] table = { 0, 100, 300, 500, 800 };
        Score += table[count] * Level;
        Lines += count;
        int previousLevel = Level;
        Level = 1 + Lines / 10;
        if (Level > previousLevel)
        {
            AudioManager.Instance.PlaySFX(5);
        }
        Charge = Mathf.Min(5, Charge + count);
    }
    public void AddDrop(int points)
    {
        Score += points;
    }
    public bool TryUseCharge()
    {
        if (Charge < 5)
        {
            return false;
        }
        Charge = 0;
        return true;
    }
}
