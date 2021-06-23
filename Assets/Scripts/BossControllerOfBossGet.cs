using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossControllerOfBossGet : MonoBehaviour
{
    public GameObject BossGet;
    PlayerStatus player_status;
    PlayerControllerScript player_controller;
    // Start is called before the first frame update
    void Start()
    {
        player_status = GameObject.FindWithTag("Player").GetComponent<PlayerStatus>();
        player_controller = GameObject.FindWithTag("Player").GetComponent<PlayerControllerScript>();
        player_status.HPSet(100);
        player_controller.BlockMode = false;
        player_controller.ResetAttacks();
        player_controller.BlockPermit = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
