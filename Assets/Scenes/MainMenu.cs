using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject credits;
    [SerializeField] private GameObject regularPanel;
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
}
