using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPositionEventBoss : MonoBehaviour
{
    public Vector2 Position;
    GameObject Player;
    BossControllerScript boss_controller_script;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        boss_controller_script = GameObject.FindWithTag("BossController").GetComponent<BossControllerScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Player == null)
        {
            Player = GameObject.FindWithTag("Player");
        }
        if(Player.transform.position.x >= Position.x)
        {
            boss_controller_script.Permit = true;
        }
    }
}
