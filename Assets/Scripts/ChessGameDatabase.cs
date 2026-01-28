using UnityEngine;

[CreateAssetMenu(
    fileName = "ChessGameDatabase",
    menuName = "Chess/Chess Game Database"
)]
public class ChessGameDatabase : ScriptableObject
{
    public ChessGameData[] games;
}
