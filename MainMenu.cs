using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public GameObject MenuCanvas;
    public GameObject ControlCanvas;
    public GameObject SettingsCanvas;
    // Start is called before the first frame update
    void Start()
    {
        SetMasterVolume(1.0f);
        MenuCanvas.SetActive(true);
        ControlCanvas.SetActive(false);
        SettingsCanvas.SetActive(false);
    }
    // Update is called once per frame
    void Update()
    {

    }
    
    public void Play()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("test");
    }

    public void Settings()
    {
        MenuCanvas.SetActive(false);
        SettingsCanvas.SetActive(true);
    }

    public void Controls()
    {
        MenuCanvas.SetActive(false);
        ControlCanvas.SetActive(true);
    }

    public void CloseControls()
    {
        ControlCanvas.SetActive(false);
        SettingsCanvas.SetActive(false);
        MenuCanvas.SetActive(true);
    }

    public UnityEngine.UI.Slider masterVolumeSlider;
    private const string MasterVolumePrefKey = "MasterVolume";

    private void OnEnable()
    {
        float v = PlayerPrefs.GetFloat(MasterVolumePrefKey, 1f);
        AudioListener.volume = v;

        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.minValue = 0f;
            masterVolumeSlider.maxValue = 1f;
            masterVolumeSlider.value = v;
            masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
        }
    }

    private void OnDisable()
    {
        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.onValueChanged.RemoveListener(SetMasterVolume);
        }
    }

    public void SetMasterVolume(float volume)
    {
        float v = Mathf.Clamp01(volume);
        AudioListener.volume = v;
        PlayerPrefs.SetFloat(MasterVolumePrefKey, v);
        PlayerPrefs.Save();
    }
}
