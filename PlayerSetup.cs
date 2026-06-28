using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using TMPro;

public class PlayerSetup : MonoBehaviour
{
    public Movement movement;

    public GameObject camera;

    public TextMeshPro nameText;

    public string playerName;

    public Animator animator;
    public Animator kevinAnimator;
    private Vector3 lastPosition;
    public float movementThreshold = 0.01f;

    public GameObject normal;
    public GameObject kevin;

    public GameObject weapon;

    void Awake()
    {
        photonView = GetComponent<PhotonView>();
    }

    void Start()
    {
        lastPosition = transform.position;
    }

    private PhotonView photonView;
    private bool lastIsMoving = false;

    void Update()
    {
        if (!movement || !movement.enabled || animator == null || kevinAnimator == null) return;

        if (photonView == null) photonView = GetComponent<PhotonView>();

        Vector3 delta = transform.position - lastPosition;
        bool isMoving = delta.sqrMagnitude > movementThreshold * movementThreshold;

        animator.SetBool("isRunning", isMoving);
        kevinAnimator.SetBool("isRunning", isMoving);

        if (photonView != null && photonView.IsMine && isMoving != lastIsMoving)
        {
            photonView.RPC("SetRunningRPC", RpcTarget.OthersBuffered, isMoving);
        }

        lastIsMoving = isMoving;
        lastPosition = transform.position;
    }

    [PunRPC]
    public void SetRunningRPC(bool isRunning)
    {
        if (animator != null)
        {
            animator.SetBool("isRunning", isRunning);
        }

        if (kevinAnimator != null)
        {
            kevinAnimator.SetBool("isRunning", isRunning);
        }
    }

    public Transform TPWeaponHolder;

    public void isLocalPlayer()
    {
        if (photonView == null) photonView = GetComponent<PhotonView>();

        if (photonView != null && photonView.IsMine)
        {
            TPWeaponHolder.gameObject.SetActive(false);
            movement.enabled = true;
            camera.SetActive(true);
        }
        else
        {
            if (TPWeaponHolder != null) TPWeaponHolder.gameObject.SetActive(true);
            if (movement != null) movement.enabled = false;
            if (camera != null) camera.SetActive(false);
        }
    }

    [PunRPC]
    public void setTPWeapon(int _weaponIndex)
    {
        foreach(Transform weapon in TPWeaponHolder)
        {
            weapon.gameObject.SetActive(false);
        }

        TPWeaponHolder.GetChild(_weaponIndex).gameObject.SetActive(true);
    }

    private void ApplyName(string _name)
    {
        playerName = _name;
        if (nameText != null) nameText.text = _name;

        bool isKevin = !string.IsNullOrEmpty(_name) && _name.ToLower().Contains("kevin");
        if (normal != null) normal.SetActive(!isKevin);
        if (kevin != null) kevin.SetActive(isKevin);
    }

    public void SetNameNetworked(string _name)
    {
        if (photonView == null) photonView = GetComponent<PhotonView>();

        if (photonView != null)
        {
            photonView.RPC(nameof(SetName), RpcTarget.AllBufferedViaServer, _name);
        }
        else
        {
            ApplyName(_name);
        }
    }

    [PunRPC]
    public void SetName(string _name)
    {
        ApplyName(_name);
    }

}
