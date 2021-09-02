using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChaseCameraToPlayer : MonoBehaviour
{
    public float smoothing;
    public GameObject Player;
    public GameObject Boss;

    public bool ChaseMode = true;

    private bool once = false;

    PlayerSwordManControllerScript player_controller_script;

    public Vector2 MaxPosition;
    public Vector2 MinPosition;

    Vector2 MyPosition;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        player_controller_script = Player.GetComponent<PlayerSwordManControllerScript>();
        if(MaxPosition.x == 0 && MaxPosition.y == 0 && MinPosition.x == 0 && MinPosition.y == 0){
            Debug.LogWarning("MaxPosition MinPositionが0です。 By ChaseCameraToPlayerScript. ");
        }
    }

    // Update is called once per frame

    private void Update() {
        if(Player == null){
            Player = GameObject.FindWithTag("Player");
        }
        MyPosition = new Vector2(this.transform.position.x, this.transform.position.y);
    }
    void LateUpdate()
    {
        Vector3 TargetTransform = new Vector3(Player.transform.position.x, Player.transform.position.y + 2.3f, transform.position.z);
        // TargetTransform.y = Mathf.Clamp(TargetTransform.x, MinPosition.x, MinPosition.y);
        if(MaxPosition.x != 0 && MaxPosition.y != 0 && MinPosition.x != 0 && MinPosition.y != 0){
            TargetTransform.x = Mathf.Clamp(TargetTransform.x, MinPosition.x, MaxPosition.x);
            TargetTransform.y = Mathf.Clamp(TargetTransform.y, MinPosition.y, MaxPosition.y);
        }
        if(Player == null)
        {
            Player = GameObject.FindWithTag("Player");
        }
        if (ChaseMode && Player != null)
        {
            this.gameObject.transform.position = Vector3.Lerp(transform.position, TargetTransform, smoothing);

        }
    }

}
