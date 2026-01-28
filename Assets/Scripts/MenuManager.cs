using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void EnterGame()
    {
        LoadingManager.Instance.Show();
        StartCoroutine(LoadGame());
    }
    public void NewGame()
    {
        LoadingManager.Instance.Show();
        StartCoroutine(LoadGame());
        PlayerPrefs.DeleteKey("Score");
    }

    IEnumerator LoadGame()
    {
        AsyncOperation op = SceneManager.LoadSceneAsync("GamePlay");
        op.allowSceneActivation = false;

        while (op.progress < 0.9f)
            yield return null;

        yield return new WaitForSeconds(0.2f);

        op.allowSceneActivation = true;

    }

    public void PressButton()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.clickSound);
    }
}

