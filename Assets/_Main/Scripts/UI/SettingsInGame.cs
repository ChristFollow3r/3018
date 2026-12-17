using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Audio;
using System;

public class SettingsInGame : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI currentObjective;
    [SerializeField] private TextMeshProUGUI tipText;
    [SerializeField] private TextMeshProUGUI tutorialText;
    [SerializeField] private GameObject inventoryUI;
    [SerializeField] private Button menuButton;
    [SerializeField] private Button openSettings;


    [SerializeField] private AudioMixer worldMixer;
    [SerializeField] private Slider master;
    [SerializeField] private Slider ambient;
    [SerializeField] private Slider vfx;

    [SerializeField] private GameObject panel;

    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip buttonSound;
    public void OpenMenu()
    {
        currentObjective.enabled = false;
        tipText.enabled = false;
        tutorialText.enabled = false;
        inventoryUI.SetActive(false);
        panel.SetActive(true);
        menuButton.enabled = false;
        openSettings.enabled = false;
    }

    public void CloseMenu()
    {
        currentObjective.enabled = true;
        tipText.enabled = true;
        tutorialText.enabled = true;
        inventoryUI.SetActive(true);
        panel.SetActive(false);
        menuButton.enabled = true;
        openSettings.enabled = true;
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }


    public void SetMaster(float v) => SetVolume("Master", v);
    public void SetAmbient(float v) => SetVolume("Ambient", v);
    public void SetVFX(float v) => SetVolume("VFX", v);
    private void SetVolume(string bruh, float value)
    {
        worldMixer.SetFloat(bruh, Mathf.Log10(value) * 20f); // Ni p**** idea de que hace log10, john, thanks
    }

    public void PlayButtonSound()
    {
        source.PlayOneShot(buttonSound);
    }


}
