using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public static MenuManager instance { get; private set; }
    
    [Range(0, 5)] private int levelsUnlocked;
    [Range(0, 5)] public int levelSelectedIndex = 0;

    private GameObject pauseMenu;
    private GameObject previousMenu;
    GameObject currentMenu;
    
    [Range(0, 100)] public int generalVolume = 100;
    [Range(0, 100)] public int vfxVolume = 100;
    [Range(0, 100)] public int musicVolume = 100;

    private bool debugMode;
    
    private void Awake() 
    { 
        if (instance != null && instance != this) 
        { 
            Destroy(this); 
        } 
        else 
        { 
            instance = this; 
        } 
    }

    private void Start()
    {
        pauseMenu = FindObjectOfType<Canvas>().transform.GetChild(4).gameObject;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        if (pauseMenu!=null)
        {
            pauseMenu.SetActive(!pauseMenu.activeSelf);
        }
        else
        {
            Debug.Log("Impossible de mettre pause ici");
        }
    }
    
    public void LaunchGame()
    {
        if (levelsUnlocked >= levelSelectedIndex)
        {
            SceneManager.LoadScene(levelSelectedIndex + 1);
        }
        else
        {
            Debug.Log("This level is not unlocked");
        }
    }

    public void OpenWindow(GameObject window)
    {
        window.SetActive(true);
        if (pauseMenu.activeSelf)
        {
            previousMenu = pauseMenu;
        }
        else
        {
            previousMenu = window.transform.parent.GetChild(0).gameObject;
        }
        previousMenu.SetActive(false);
        currentMenu = window;
    }

    public void CloseWindow()
    {
        previousMenu.SetActive(true);
        currentMenu.SetActive(false);
        currentMenu = null;
    }

    public void ToggleFullscreen()
    {
        Screen.fullScreen = !Screen.fullScreen;
    }
    
    public void ToggleDebug()
    {
       debugMode = !debugMode;
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
