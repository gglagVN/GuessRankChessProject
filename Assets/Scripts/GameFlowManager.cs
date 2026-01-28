using UnityEngine;

public class GameFlowManager : MonoBehaviour
{
    [Header("Database")]
    public ChessGameDatabase database;

    [Header("Chess")]
    public ChessBoardRenderer chessBoardRenderer;

    [Header("Managers")]
    public EloManager eloManager;

    private int currentIndex = -1;

    void Start()
    {
        NextGame();
    }

    void LoadGame()
    {
        ChessGameData game = database.games[currentIndex];

        chessBoardRenderer.LoadNewPGN(game.pgn);

        eloManager.correctEloString = game.correctElo;
        eloManager.ResetRound();
    }

    bool HasPlayed(int index)
    {
        return PlayerPrefs.GetInt("Played_" + index, 0) == 1;
    }

    void MarkPlayed(int index)
    {
        PlayerPrefs.SetInt("Played_" + index, 1);
    }

    void ResetAllPlayed()
    {
        for (int i = 0; i < database.games.Length; i++)
        {
            PlayerPrefs.DeleteKey("Played_" + i);
        }
    }

    int GetRandomUnplayedIndex()
    {
        int attempts = 0;

        while (attempts < 1000)
        {
            int index = Random.Range(0, database.games.Length);
            if (!HasPlayed(index))
                return index;

            attempts++;
        }

        ResetAllPlayed();
        return Random.Range(0, database.games.Length);
    }


    public void NextGame()
    {
        currentIndex = GetRandomUnplayedIndex();
        MarkPlayed(currentIndex);
        LoadGame();
    }
}
