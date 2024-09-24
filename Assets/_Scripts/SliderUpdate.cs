using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SliderUpdate : MonoBehaviour
{
    public void UpdateLevelSelection()
    {
        MenuManager.instance.levelSelectedIndex = (int)GetComponent<Slider>().value;
    }
    public void UpdateGeneralVolumeSlider()
    {
        MenuManager.instance.generalVolume = (int)GetComponent<Slider>().value;
    }
    public void UpdateVFXVolumeSlider()
    {
        MenuManager.instance.vfxVolume = (int)GetComponent<Slider>().value;
    }
    public void UpdateMusicVolumeSlider()
    {
        MenuManager.instance.musicVolume = (int)GetComponent<Slider>().value;
    }
}
