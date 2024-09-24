using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public static MenuManager instance { get; private set; }
    
    [Range(0, 5)] private int levelsUnlocked;
    [Range(0, 5)] public int levelSelectedIndex = 0;
    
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

    public void ToggleFullscreen()
    {
        Screen.fullScreen = !Screen.fullScreen;
    }
    
    public void ToggleDebug()
    {
       debugMode = !debugMode;
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
