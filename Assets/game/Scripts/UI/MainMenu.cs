using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject mainmenu;
    public GameObject selectCharacterAndStageMenu;
    public GameObject optionMenu;
    public GameObject controlMenu;

    void Start()
    {
        mainmenu.SetActive(true);
        selectCharacterAndStageMenu.SetActive(false);
        optionMenu.SetActive(false);
        controlMenu.SetActive(false);
    }

    public void PlayButtonClicked()
    {
        mainmenu.SetActive(false);
        selectCharacterAndStageMenu.SetActive(true);
    }

    public void OptionsButtonClicked()
    {
        mainmenu.SetActive(false);
        optionMenu.SetActive(true);
    }

    public void ControlsButtonClicked()
    {
        optionMenu.SetActive(false);
        controlMenu.SetActive(true);
    }

    public void ExitButtonClicked()
    {
        Application.Quit();
    }

    public void BackButtonClicked()
    {
        mainmenu.SetActive(true);
        selectCharacterAndStageMenu.SetActive(false);
        optionMenu.SetActive(false);
        controlMenu.SetActive(false);
    }

    public void SelectCharacterClicked(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void SelectStageClicked(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}
