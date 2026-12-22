using System.Collections.Generic;
using UnityEngine;

public class Bag : MonoBehaviour
{
    [SerializeField] private PieceData[] Pieces;
    private Queue<PieceData> activeBag = new Queue<PieceData>();
    private void PrepareBag()
    {
        List<PieceData> temp = new List<PieceData>(Pieces);

        while (temp.Count > 0)
        {
            int index = Random.Range(0, temp.Count);
            activeBag.Enqueue(temp[index]);
            temp.RemoveAt(index);
        }
    }
    public PieceData DrawFromBag()
    {
        if (activeBag == null || activeBag.Count < 1)
        {
            PrepareBag();
        }
        activeBag.TryDequeue(out PieceData piece);

        return piece;
    }
    public PieceData Peek()
    {
        if (activeBag.Count < 1)
        {
            PrepareBag();
        }

        return activeBag.Peek();
    }

}
