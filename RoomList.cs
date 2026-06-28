// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using Photon.Pun;
// using Hashtable = ExitGames.Client.Photon.Hashtable;
// using Photon.Realtime;
// using TMPro;

// public class RoomList : MonoBehaviourPunCallbacks
// {
//     public static RoomList instance;

//     public GameObject roomManagerGameObject;
//     public RoomManager roomManager;

//     public Transform roomListParent;
//     public GameObject roomListItemPrefab;
//     private List<RoomInfo> cachedRoomList = new List<RoomInfo>();


//     private void Awake()
//     {
//         instance = this;
//     }


//     public void ChangeRoomToCreateName(string _name)
//     {
//         roomManager.roomNameToJoin = _name;
//     }

//     IEnumerator Start()
//     {
//         if (PhotonNetwork.InRoom)
//         {
//             PhotonNetwork.LeaveRoom();
//             PhotonNetwork.Disconnect();
//         }

//         yield return new WaitUntil(() => !PhotonNetwork.IsConnected);

//         PhotonNetwork.ConnectUsingSettings();
//     }

//     public override void OnConnectedToMaster()
//     {
//         base.OnConnectedToMaster();

//         PhotonNetwork.JoinLobby();
//     }

//     public override void OnRoomListUpdate(List<RoomInfo> roomList)
//     {
//         if (cachedRoomList.Count <= 0)
//         {
//             cachedRoomList = roomList;
//         }

//         else
//         {
//             foreach (var room in roomList)
//             {
//                 for (int i = 0; i < cachedRoomList.Count; i++)
//                 {
//                     if (cachedRoomList[i].Name == room.Name)
//                     {
//                         List<RoomInfo> newList = cachedRoomList;

//                         if (room.RemovedFromList)
//                         {
//                             newList.Remove(newList[i]);

//                         }
//                         else
//                         {
//                             newList[i] = room;
//                         }

//                         cachedRoomList = newList;
//                     }

//                     if (i == cachedRoomList.Count - 1)
//                     {
//                         cachedRoomList.Add(room);
//                     }
//                 }
//             }
//         }

//         UpdateUI();
//     }

//     void UpdateUI()
//     {
//         foreach (Transform roomItem in roomListParent)
//         {
//             Destroy(roomItem.gameObject);
//         }

//         foreach (var room in cachedRoomList)
//         {
//             GameObject roomItem = Instantiate(roomListItemPrefab, roomListParent);
//             roomItem.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = room.Name;
//             roomItem.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = room.PlayerCount + "/" + room.MaxPlayers;

//             roomItem.GetComponent<RoomItemButton>().roomName = room.Name;
//         }
//     }

//     public void JoinRoomByName(string roomName)
//     {
//         roomManager.roomNameToJoin = roomName;
//         roomManagerGameObject.SetActive(true);
//     }

// }