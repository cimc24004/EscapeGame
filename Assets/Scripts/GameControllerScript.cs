using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameControllerScript : MonoBehaviour
{
    public enum PlayerNowSkin
    {
        SwordMan,
        GunMan
    }

    public GameObject BackGroundCamera;
    public GameObject AttackSoundObject;
    public GameObject GardSoundObject;
    public GameObject AttackedSoundObject;
    public GameObject DeadSoundObject;

    public GameObject SliderHPObject;
    public GameObject SliderSpecialAttackObject;

    public PlayerNowSkin player_now_skin;

    GameObject Player;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        if (Player.GetComponent<PlayerStatusGunMan>() != null)
        {
            player_now_skin = PlayerNowSkin.GunMan;
        }
        else if (Player.GetComponent<PlayerStatus>() != null)
        {
            player_now_skin = PlayerNowSkin.SwordMan;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(Player == null)
        {
            Player = GameObject.FindWithTag("Player");
        }
        else
        {
            if (Player.GetComponent<PlayerStatusGunMan>() != null)
            {
                player_now_skin = PlayerNowSkin.GunMan;
            }
            else if (Player.GetComponent<PlayerStatus>() != null)
            {
                player_now_skin = PlayerNowSkin.SwordMan;
            }
        }

    }
}
