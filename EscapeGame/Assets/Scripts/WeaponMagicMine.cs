using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponMagicMine : MonoBehaviour
{
    GameObject Player;

    bool col;

    PlayerMoveScript player_move;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        player_move = Player.GetComponent<PlayerMoveScript>();
    }

    // Update is called once per frame
    void Update()
    {
        Player.layer = LayerMask.NameToLayer("Player");
    }

    void OnTriggerEnter2D(Collider2D other) {
        if(other.gameObject.tag == "Player"){
            // PlayerMoveScript player_move = other.GetComponent<PlayerMoveScript>();
            // player_move.RollPermit = false;
            // player_move.Hitting = true;
            col = true;
            // player_move.RollReset();
        }
    }
}
