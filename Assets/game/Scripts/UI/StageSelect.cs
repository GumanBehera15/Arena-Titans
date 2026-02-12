using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class StageSelect : MonoBehaviour
{
   public void SelectStage(string sceneName)
    {
      SceneManager.LoadScene(sceneName);
    }
    public void BackToMainMenu()
      {
          SceneManager.LoadScene("MainMenu");
      }
}
