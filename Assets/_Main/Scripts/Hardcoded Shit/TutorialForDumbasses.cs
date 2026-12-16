using System.Collections;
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
        tutorialText.enabled = true;
        StartCoroutine(EndTutorial());
    }

    private IEnumerator EndTutorial()
    {
        yield return new WaitForSeconds(12f);
        HideTutorial();
    }
}
