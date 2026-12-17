using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject credits;
    [SerializeField] private GameObject regularPanel;
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip buttonSound;
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void Exitgame()
    {
        Application.Quit();
    }

    public void OpenCredits()
    {
        credits.SetActive(true);
        regularPanel.SetActive(false);
    }

    public void CloseCredits()
    {
        credits.SetActive(false);
        regularPanel.SetActive(true);
    }

    public void PlayButtonSound()
    {
        source.PlayOneShot(buttonSound);
    }
}
