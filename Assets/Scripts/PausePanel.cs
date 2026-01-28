using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PausePanel : MonoBehaviour
{
    public Slider musicSlider;
    public Slider sfxSlider;
    public GameObject pausePanel;

    void Start()
    {
        pausePanel.SetActive(false);
    }
    public void SetVolume()
    {
        AudioManager.Instance.musicSource.volume = musicSlider.value;
        PlayerPrefs.SetFloat("MusicVol", musicSlider.value);
        AudioManager.Instance.sfxSource.volume = sfxSlider.value;
        PlayerPrefs.SetFloat("SFXVol", sfxSlider.value);
    }
    public void Continue()
    {
        pausePanel.SetActive(false);
    }
    public void Pause()
    {
        if (pausePanel.activeSelf == false)
            pausePanel.SetActive(true);
        else
            pausePanel.SetActive(false);
    }

    public void Home()
    {
        LoadingManager.Instance.Show();
        StartCoroutine(LoadScene());
    }

    IEnumerator LoadScene()
    {
        AsyncOperation op = SceneManager.LoadSceneAsync("Menu");
        op.allowSceneActivation = false;

        while (op.progress < 0.9f)
            yield return null;

        yield return new WaitForSeconds(0.2f);

        op.allowSceneActivation = true;

    }
}
