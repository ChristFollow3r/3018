using TMPro;
using UnityEngine;

public class TutorialForDumbasses : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI tutorialText;

    public void HideTutorial()
    {
        tutorialText.enabled = false;
    }

    public void ChangeTutorial(string newText)
    {
        tutorialText.text = newText;
    }
}
