using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HomeScreenAudioManager : MonoBehaviour
{
    public AudioSource deceptaconTheme;
    public AudioSource talibanTheme;
    public AudioSource totrTheme;
    // Start is called before the first frame update
    void Start()
    {
        // deceptaconTheme.Play();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (deceptaconTheme.isPlaying)
            {
                deceptaconTheme.Stop();
                if (talibanTheme != null) talibanTheme.Play();
            }
            else if (talibanTheme.isPlaying)
            {
                talibanTheme.Stop();
                if (totrTheme != null) totrTheme.Play();
            }
            else if (totrTheme.isPlaying)
            {
                totrTheme.Stop();
                if (deceptaconTheme != null) deceptaconTheme.Play();
            }
            else
            {
                if (deceptaconTheme != null) deceptaconTheme.Play();
            }
        }
    }
}
