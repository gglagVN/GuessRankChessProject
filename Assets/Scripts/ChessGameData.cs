using UnityEngine;

[CreateAssetMenu(
    fileName = "ChessGame",
    menuName = "Chess/Chess Game Data"
)]
public class ChessGameData : ScriptableObject
{
    [Header("Game Info")]
    public string playerName;

    [Header("Correct Answer")]
    public string correctElo;

    [Header("PGN")]
    [TextArea(6, 20)]
    public string pgn;
}
