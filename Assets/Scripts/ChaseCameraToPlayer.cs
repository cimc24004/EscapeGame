using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[ExecuteInEditMode]
public class ChaseCameraToPlayer : MonoBehaviour
{
    public float smoothing;
    public GameObject Player;
    public GameObject Boss;

    public bool ChaseMode = true;

    private bool once = false;

    PlayerSwordManControllerScript player_controller_script;


    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        player_controller_script = Player.GetComponent<PlayerSwordManControllerScript>();
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if(Player == null)
        {
            Player = GameObject.FindWithTag("Player");
        }
        if (ChaseMode && Player != null)
        {
            Vector3 TargetTransform = new Vector3(Player.transform.position.x, Player.transform.position.y + 1.3f, transform.position.z);
            this.gameObject.transform.position = Vector3.Lerp(transform.position, TargetTransform, smoothing);
        }


    }

}
