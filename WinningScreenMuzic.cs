using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WinningScreenMuzic : MonoBehaviour
{
    public AudioSource winMusic;
    // Start is called before the first frame update
    void Start()
    {
        winMusic.Play();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }
}
