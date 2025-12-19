using UnityEngine;
using TMPro;

public class EloManager : MonoBehaviour
{
    public GameObject acceptButton;
    public TextMeshProUGUI guessElo;
    public GameObject acceptPanel;

    void Start()
    {
        acceptButton.SetActive(false);
        acceptPanel.SetActive(false);
    }

    public void IsChoose(string elo)
    {
        acceptButton.SetActive(true);
        guessElo.text = "Your Guess \n" + elo;
    }

    public void IsAccept()
    {
        acceptPanel.SetActive(true);
    }
}
