using UnityEngine;
using UnityEngine.UI;

public class ChessPiece : MonoBehaviour
{
    public char fenChar;
    public Image image;
    public Square currentSquare;

    public bool IsWhite => char.IsUpper(fenChar);

    void Awake()
    {
        image = GetComponent<Image>();
    }
}
