using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StairsIntoPlayerScript : MonoBehaviour
{
    public enum IntoOrOut{
        Into,
        Out
    }
    private EdgeCollider2D edge_collider;
    private Collider2D my_collider;
    
    private float isTriggerTimeNow;
    public float isTriggerTime;
    public bool isEnabledByClosingStairs;
    public bool ThroughMode;
    // 外か中か
    public IntoOrOut into_or_out;
    private bool isEnabled = true;
    private GameObject Player;
    private CapsuleCollider2D player_collision;
    private GroundCheckScript ground_check_script;
    private PlayerProMove player_move_script;
    private bool Col;
    private float PlayerToMeDistanceX;
    private Vector2 GroundCheckToMine;
    private bool IgnoreCollisionMode = false;
    private bool TriggerTimeStart = false;
    // Start is called before the first frame update
    void Start()
    {
        edge_collider = this.gameObject.GetComponent<EdgeCollider2D>();
        Player = GameObject.FindWithTag("Player");
        player_collision = Player.GetComponent<CapsuleCollider2D>();
        player_move_script = Player.GetComponent<PlayerProMove>();
        my_collider = this.gameObject.GetComponent<Collider2D>();
        ground_check_script = player_move_script.ground_check_script;
        isEnabled = true;
        
    }

    // Update is called once per frame
    void Update()
    {
        GroundCheckToMine = new Vector2(ground_check_script.transform.position.x - this.gameObject.transform.position.x, ground_check_script.transform.position.y - my_collider.bounds.center.y);
        PlayerToMeDistanceX = Mathf.Abs(Player.transform.position.x - this.transform.position.x);
        if(Col && !IgnoreCollisionMode){
            if(player_move_script.y < 0 && !player_move_script.RollMode && player_move_script.ground_check_script.Ground){
                Physics2D.IgnoreCollision(my_collider, player_collision, true);
                TriggerTimeStart = true;
            }
        }else{
            // isTriggerTimeNow = 0;
        }

        if(TriggerTimeStart){
            isTriggerTimeNow += Time.deltaTime;
            if(isTriggerTimeNow > isTriggerTime){
                Debug.Log("--------isTriggerTime-----------Reset");
                IgnoreCollisionMode = true;
                TriggerTimeStart = false;
                isTriggerTimeNow = 0;
            }
        }
        if(IgnoreCollisionMode){
            Debug.Log("PlayerTOMeDistanceX--------------------111111111111");
            if(GroundCheckToMine.y >= 0){
                Debug.Log("GroundCheckToMine.y----------------------->=0");
                Physics2D.IgnoreCollision(my_collider, player_collision, false);
                IgnoreCollisionMode = false;
            }else{
                Physics2D.IgnoreCollision(my_collider, player_collision, true);
            }
        }


    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.tag == "Player"){
            Col = true;
        }
    }

    private  void OnCollisionExit2D(Collision2D other)
    {
        if(other.gameObject.tag == "Player"){
            Col = false;
        }
    }
}
