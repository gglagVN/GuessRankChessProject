using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class EloManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject acceptButton;
    public GameObject panelResult;
    public GameObject blocker;

    public TextMeshProUGUI guessElo;
    public TextMeshProUGUI correctElo;
    public TextMeshProUGUI score;

    [Header("Data")]
    public string correctEloString;

    private string guessEloString = "";
    private int scorePoint;
    private bool isAccept = false;
    public GameObject pausePanel;

    private Animator anim;
    private Outline outline;

    // ===================== AWAKE =====================
    void Awake()
    {
        if (panelResult != null)
        {
            anim = panelResult.GetComponent<Animator>();
            outline = panelResult.GetComponent<Outline>();
        }
    }

    // ===================== START =====================
    void Start()
    {
        scorePoint = PlayerPrefs.GetInt("Score", 0);

        if (blocker != null) blocker.SetActive(false);
        if (acceptButton != null) acceptButton.SetActive(false);
        if (panelResult != null) panelResult.SetActive(false);

        if (outline != null) outline.enabled = false;



        if (score != null)
            score.text = "Score: " + scorePoint;
    }

    // ===================== PLAYER CHOOSE =====================
    public void IsChoose(string elo)
    {
        guessEloString = elo;

        if (acceptButton != null)
            acceptButton.SetActive(true);

        if (guessElo != null)
            guessElo.text = "Your Guess\n" + elo;
    }

    // ===================== ACCEPT =====================
    public void IsAccept()
    {
        isAccept = true;
        Invoke("IsCorrect", 2f);
        if (blocker != null)
            blocker.SetActive(true);
        if (correctElo != null)
            correctElo.text = "Correct Rating\n" + correctEloString;

    }

    // ===================== CHECK RESULT =====================
    void IsCorrect()
    {
        if (panelResult != null)
            panelResult.SetActive(true);
        if (outline == null) return;

        outline.enabled = true;

        if (!string.IsNullOrEmpty(guessEloString) &&
            guessEloString == correctEloString &&
            isAccept)
        {
            outline.effectColor = Color.green;
            AudioManager.Instance.PlaySFX(AudioManager.Instance.correctSound);
            int oldScore = scorePoint;
            scorePoint += 10;

            PlayerPrefs.SetInt("Score", scorePoint);

            StopAllCoroutines();
            StartCoroutine(AnimateScore(oldScore, scorePoint));
        }
        else
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.wrongSound);
            outline.effectColor = Color.red;

            if (score != null)
                score.text = "Score: " + scorePoint;
        }
    }

    // ===================== SCORE ANIMATION =====================
    IEnumerator AnimateScore(int start, int end)
    {
        yield return new WaitForSeconds(2.5f);

        int current = start;
        while (current < end)
        {
            current++;
            if (score != null)
                score.text = "Score: " + current;

            yield return new WaitForSeconds(0.05f);
        }
    }

    // ===================== NEXT GAME =====================
    public void PlayNextGame()
    {
        if (anim != null)
            anim.SetTrigger("isNext");
        StartCoroutine(LoadNextGame());
    }

    IEnumerator LoadNextGame()
    {
        yield return new WaitForSeconds(2f);

        if (panelResult != null)
            panelResult.SetActive(false);
    }
    public void PressButton()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.clickSound);
    }

    // ===================== RESET ROUND =====================
    public void ResetRound()
    {
        isAccept = false;
        guessEloString = "";

        if (acceptButton != null)
            acceptButton.SetActive(false);

        if (blocker != null)
            blocker.SetActive(false);
        if (outline != null)
            outline.enabled = false;
        if (guessElo != null)
            guessElo.text = "Your Guess\n";
        if (correctElo != null)
            correctElo.text = "Correct Rating\n";

    }


}
