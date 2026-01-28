using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using System.Text.RegularExpressions;

public class ChessBoardRenderer : MonoBehaviour
{
    [TextArea(10, 20)]
    public string pgnText;

    [Header("Prefabs")]
    public GameObject squarePrefab;
    public GameObject piecePrefab;

    [Header("Board")]
    public Square[] squares = new Square[64];

    [Header("Sprites")]
    public Sprite wp, wn, wb, wr, wq, wk;
    public Sprite bp, bn, bb, br, bq, bk;

    string[] moves;
    int currentMoveIndex = -1;

    Square lastFrom, lastTo;
    Square enPassantSquare;

    string startFEN = "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR";
    Color highlightColor = new Color(0.97f, 0.87f, 0.45f);

    float autoTimer;
    public float autoDelay = 0.25f;

    // ===================== START =====================
    void Awake()
    {
        CreateBoard();
        LoadFEN(startFEN);
    }

    // ===================== UPDATE (KEYBOARD) =====================
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow)) NextMove();
        if (Input.GetKeyDown(KeyCode.LeftArrow)) PrevMove();

        if (Input.GetKey(KeyCode.UpArrow)) AutoNext();
        if (Input.GetKey(KeyCode.DownArrow)) AutoPrev();

        if (Input.GetKeyDown(KeyCode.Home)) GoStart();
        if (Input.GetKeyDown(KeyCode.End)) GoEnd();
    }
    public void LoadNewPGN(string newPGN)
    {
        pgnText = newPGN;

        ClearBoard();
        LoadFEN(startFEN);

        currentMoveIndex = -1;
        autoTimer = 0;
        enPassantSquare = null;

        moves = ParsePGN(pgnText);
    }

    void AutoNext()
    {
        autoTimer += Time.deltaTime;
        if (autoTimer >= autoDelay)
        {
            autoTimer = 0;
            NextMove();
        }
    }

    void AutoPrev()
    {
        autoTimer += Time.deltaTime;
        if (autoTimer >= autoDelay)
        {
            autoTimer = 0;
            PrevMove();
        }
    }

    // ===================== PGN =====================
    string[] ParsePGN(string pgn)
    {
        pgn = Regex.Replace(pgn, @"\[.*?\]", "");
        pgn = Regex.Replace(pgn, @"\{.*?\}", "");
        pgn = Regex.Replace(pgn, @"\d+\.", "");
        pgn = Regex.Replace(pgn, @"[!?]+", "");

        pgn = pgn.Replace("1-0", "")
                 .Replace("0-1", "")
                 .Replace("1/2-1/2", "")
                 .Replace("\n", " ")
                 .Replace("\r", " ");

        return pgn.Split(new[] { ' ', '\t' },
            System.StringSplitOptions.RemoveEmptyEntries).ToArray();
    }

    // ===================== BOARD =====================
    void CreateBoard()
    {
        for (int rank = 7; rank >= 0; rank--)
        {
            for (int file = 0; file < 8; file++)
            {
                Square sq = Instantiate(squarePrefab, transform).GetComponent<Square>();
                sq.file = file;
                sq.rank = rank;
                sq.index = rank * 8 + file;
                squares[sq.index] = sq;

                bool isWhite = (rank + file) % 2 == 1;
                sq.image.color = isWhite
                    ? new Color(0.93f, 0.93f, 0.82f)
                    : new Color(0.35f, 0.45f, 0.25f);

                sq.baseColor = sq.image.color;
            }
        }
    }

    // ===================== FEN =====================
    void LoadFEN(string fen)
    {
        int file = 0, rank = 7;

        foreach (char c in fen)
        {
            if (c == '/')
            {
                rank--; file = 0; continue;
            }
            if (char.IsDigit(c))
            {
                file += c - '0'; continue;
            }

            Square sq = squares[rank * 8 + file];
            ChessPiece p = Instantiate(piecePrefab, sq.transform).GetComponent<ChessPiece>();
            p.fenChar = c;
            p.image.sprite = GetSprite(c);
            p.currentSquare = sq;
            sq.piece = p;
            p.transform.localPosition = Vector3.zero;
            file++;
        }
    }

    Sprite GetSprite(char c)
    {
        switch (c)
        {
            case 'P': return wp;
            case 'N': return wn;
            case 'B': return wb;
            case 'R': return wr;
            case 'Q': return wq;
            case 'K': return wk;
            case 'p': return bp;
            case 'n': return bn;
            case 'b': return bb;
            case 'r': return br;
            case 'q': return bq;
            case 'k': return bk;
        }
        return null;
    }

    // ===================== MOVE CONTROL =====================
    void NextMove()
    {
        if (currentMoveIndex + 1 >= moves.Length) return;
        currentMoveIndex++;
        AudioManager.Instance.PlaySFX(AudioManager.Instance.MovePiecesSound);
        PlayMove(moves[currentMoveIndex], currentMoveIndex % 2 == 0);
    }

    void PrevMove()
    {
        if (currentMoveIndex < 0) return;

        ClearBoard();
        LoadFEN(startFEN);
        currentMoveIndex--;
        AudioManager.Instance.PlaySFX(AudioManager.Instance.MovePiecesSound);
        for (int i = 0; i <= currentMoveIndex; i++)
            PlayMove(moves[i], i % 2 == 0);
    }

    void GoStart()
    {
        if (currentMoveIndex < 0) return;
        ClearBoard();
        LoadFEN(startFEN);
        AudioManager.Instance.PlaySFX(AudioManager.Instance.MovePiecesSound);
        currentMoveIndex = -1;
    }

    void GoEnd()
    {
        while (currentMoveIndex + 1 < moves.Length)
            NextMove();
    }

    // ===================== CORE =====================
    void PlayMove(string move, bool whiteTurn)
    {
        ClearHighlight();


        if (move == "O-O" || move == "O-O-O")
        {
            Castle(move, whiteTurn);
            return;
        }

        bool isCapture = move.Contains("x");

        char promoteTo = '\0';
        if (move.Contains("="))
        {
            int eq = move.IndexOf('=');
            promoteTo = move[eq + 1];
            move = move.Substring(0, eq);
        }

        move = move.Replace("+", "").Replace("#", "");

        char disFile = '\0', disRank = '\0';
        if (char.IsUpper(move[0]) && move.Length > 3)
        {
            if (move[1] >= 'a' && move[1] <= 'h') disFile = move[1];
            else if (move[1] >= '1' && move[1] <= '8') disRank = move[1];
        }

        char pawnFromFile = '\0';
        if (!char.IsUpper(move[0]) && move.Length >= 4)
            pawnFromFile = move[0];

        move = move.Replace("x", "");

        int targetFile = move[^2] - 'a';
        int targetRank = move[^1] - '1';
        Square target = squares[targetRank * 8 + targetFile];

        char pieceChar = char.IsUpper(move[0]) ? move[0] : 'P';

        foreach (Square from in squares)
        {
            if (from.piece == null) continue;
            ChessPiece p = from.piece;

            if (p.IsWhite != whiteTurn) continue;
            if (char.ToUpper(p.fenChar) != pieceChar) continue;

            if (disFile != '\0' && from.file != disFile - 'a') continue;
            if (disRank != '\0' && from.rank != disRank - '1') continue;
            if (pieceChar == 'P' && pawnFromFile != '\0' &&
                from.file != pawnFromFile - 'a') continue;

            if (!CanMove(p, from, target, isCapture)) continue;

            MovePiece(from, target);

            if (pieceChar == 'P' && promoteTo != '\0')
            {
                bool isWhite = p.IsWhite;
                Destroy(p.gameObject);
                target.piece = null;

                char fen = isWhite ? promoteTo : char.ToLower(promoteTo);
                ChessPiece np = Instantiate(piecePrefab, target.transform)
                    .GetComponent<ChessPiece>();
                np.fenChar = fen;
                np.image.sprite = GetSprite(fen);
                np.currentSquare = target;
                target.piece = np;
                np.transform.localPosition = Vector3.zero;
            }

            enPassantSquare =
                pieceChar == 'P' && Mathf.Abs(from.rank - targetRank) == 2
                ? squares[((from.rank + targetRank) / 2) * 8 + targetFile]
                : null;

            return;
        }
    }

    // ===================== MOVE RULE =====================
    bool CanMove(ChessPiece p, Square from, Square to, bool isCapture)
    {
        int df = to.file - from.file;
        int dr = to.rank - from.rank;
        int adf = Mathf.Abs(df);
        int adr = Mathf.Abs(dr);

        switch (char.ToUpper(p.fenChar))
        {
            case 'P':
                int dir = p.IsWhite ? 1 : -1;
                if (!isCapture && df == 0)
                {
                    if (dr == dir && to.piece == null) return true;
                    if (dr == 2 * dir && from.rank == (p.IsWhite ? 1 : 6))
                        return to.piece == null;
                }
                if (isCapture && adf == 1 && dr == dir) return true;
                return false;

            case 'N': return (adf == 1 && adr == 2) || (adf == 2 && adr == 1);
            case 'B': return adf == adr && PathClear(from, to);
            case 'R': return (df == 0 || dr == 0) && PathClear(from, to);
            case 'Q': return (adf == adr || df == 0 || dr == 0) && PathClear(from, to);
            case 'K': return adf <= 1 && adr <= 1;
        }
        return false;
    }

    bool PathClear(Square from, Square to)
    {
        int df = to.file > from.file ? 1 : to.file < from.file ? -1 : 0;
        int dr = to.rank > from.rank ? 1 : to.rank < from.rank ? -1 : 0;

        int f = from.file + df;
        int r = from.rank + dr;

        while (f != to.file || r != to.rank)
        {
            if (squares[r * 8 + f].piece != null) return false;
            f += df;
            r += dr;
        }
        return true;
    }

    // ===================== CASTLE =====================
    void Castle(string move, bool white)
    {
        int rank = white ? 0 : 7;
        MovePiece(squares[rank * 8 + 4],
                  squares[rank * 8 + (move == "O-O" ? 6 : 2)]);
        MovePiece(squares[rank * 8 + (move == "O-O" ? 7 : 0)],
                  squares[rank * 8 + (move == "O-O" ? 5 : 3)]);
    }

    // ===================== MOVE PIECE =====================
    void MovePiece(Square from, Square to)
    {
        if (to.piece) Destroy(to.piece.gameObject);

        ChessPiece p = from.piece;
        from.piece = null;
        to.piece = p;
        p.currentSquare = to;
        p.transform.SetParent(to.transform);
        p.transform.localPosition = Vector3.zero;

        lastFrom = from;
        lastTo = to;
        from.image.color = highlightColor;
        to.image.color = highlightColor;
    }

    // ===================== UTIL =====================
    void ClearHighlight()
    {
        if (lastFrom) lastFrom.image.color = lastFrom.baseColor;
        if (lastTo) lastTo.image.color = lastTo.baseColor;
    }

    void ClearBoard()
    {
        foreach (Square sq in squares)
        {
            if (sq.piece) Destroy(sq.piece.gameObject);
            sq.piece = null;
            sq.image.color = sq.baseColor;
        }
        enPassantSquare = null;
        lastFrom = lastTo = null;
    }
}
