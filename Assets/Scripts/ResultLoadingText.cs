using TMPro;
using UnityEngine;
using System.Collections;

public class ResultLoadingText : MonoBehaviour
{
    public TextMeshProUGUI text;
    public float speed = 0.4f;

    Coroutine runCoroutine;
    public void StartResult()
    {
        if (runCoroutine != null) return;
        runCoroutine = StartCoroutine(RunDots());
    }

    public void StopResult(string finalText)
    {
        if (runCoroutine != null)
        {
            StopCoroutine(runCoroutine);
            runCoroutine = null;
        }
        text.text = finalText;
    }

    IEnumerator RunDots()
    {
        int dot = 0;
        while (true)
        {
            dot = (dot + 1) % 4;
            text.text = "Result" + new string('.', dot);
            yield return new WaitForSeconds(speed);
        }
    }
}
