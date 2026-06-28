using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Photon.Pun;
using TMPro;
using Photon.Pun.UtilityScripts;
using Photon.Realtime;

public class Leaderboard : MonoBehaviour
{
    public GameObject playerHolder;

    [Header("Options")]

    public float refreshRate = 1f;

    [Header("UI")]

    public GameObject[] slots;
    public TextMeshProUGUI[] nameText;
    public TextMeshProUGUI[] scoreText;
    public TextMeshProUGUI[] kdText;

    public GameObject mainCam;
    public TextMeshPro playerNameText;

    public GameObject normal;
    public GameObject kevin;

    void Start()
    {
        InvokeRepeating(nameof(Refresh), 1f, refreshRate);
    }

    public void Refresh()
    {
        foreach(var slot in slots)
        {
            slot.SetActive(false);
        }

        var sortedPlayerList = (from player in PhotonNetwork.PlayerList orderby player.GetScore() descending select player).ToList();

        int i = 0;
        
        foreach (var player in sortedPlayerList)
        {
            slots[i].SetActive(true);
            nameText[i].text = player.NickName;

            if(player.CustomProperties["kills"] != null)
            {

                kdText[i].text = player.CustomProperties["kills"].ToString() + "/" + player.CustomProperties["deaths"].ToString();
            }

            i++;
        }
    }

    void Update()
    {
        playerHolder.SetActive(Input.GetKey(KeyCode.Tab));
    }

    void FixedUpdate()
    {
        var players = from player in PhotonNetwork.PlayerList select player;

        foreach (var player in players)
        {
            player.GetScore();

            if (player.CustomProperties != null &&
                player.CustomProperties.ContainsKey("kills") &&
                player.CustomProperties["kills"] != null &&
                System.Convert.ToInt32(player.CustomProperties["kills"]) >= 10)
            {
                Debug.Log(player.NickName);
                mainCam.SetActive(true);
                playerNameText.text = player.NickName;
                if (player.NickName.Contains("kevin"))
                {
                    kevin.SetActive(true);
                    normal.SetActive(false);
                }
                else
                {
                    normal.SetActive(true);
                    kevin.SetActive(false);
                }
            }
        }
    }
}
