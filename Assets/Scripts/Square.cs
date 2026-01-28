using UnityEngine;
using UnityEngine.UI;

public class Square : MonoBehaviour
{
    public int file;   // 0 = a
    public int rank;   // 0 = rank 1
    public int index;  // rank * 8 + file

    public Image image;
    public ChessPiece piece;
    [HideInInspector] public Color baseColor;

    void Awake()
    {
        image = GetComponent<Image>();
    }
}
