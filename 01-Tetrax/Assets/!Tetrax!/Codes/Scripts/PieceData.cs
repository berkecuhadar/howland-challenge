using UnityEngine;

public enum TetraxType { I, J, L, O, S, T, Z }

[CreateAssetMenu(fileName = "PieceData", menuName = "Tetrax/PieceData")]
public class PieceData: ScriptableObject
{
    public TetraxType Type;
    public Color color;
    public Vector2Int[] Offsets;

}
