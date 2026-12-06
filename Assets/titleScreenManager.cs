using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class titleScreenManager : MonoBehaviour
{
    public void ExitGame()
    {
        Application.Quit();
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Mansionupdated");
    }
    public void ControlsScreen()
    {
        //SceneManager.LoadScene("Mansionupdated");
    }
}
