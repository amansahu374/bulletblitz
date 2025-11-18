using QuantumTek.SimpleMenu;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{

    public SM_Window instructions;
    public GameObject nextPage;

    private void Start()
    {
        Time.timeScale = 1;
    }

    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }
    public void ExitGame()
    {
        Application.Quit();
    }
    public void Close()
    {
        instructions.Toggle(!instructions.active);
    }
    public void Next()
    {
        nextPage.SetActive(!nextPage.activeInHierarchy);
    }

}
