using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class Knight_1_Enemy_Controller : MonoBehaviour
{
    public enum AttackMode{
        Attack1,
        Attack2,
        Attack3,
        AttackDown
    }
    Animator anim;
    Rigidbody2D rigid;
    public Toggle Attack1Object, Attack2Object, Attack3Object, AttackDownObject;
    
    public bool AttackGO;

    public bool AttackDownGo;


    public AttackMode attack_mode;

    GroundCheckScript ground_check_script;
    Kngiht_1_EnemyMoveScript knight_1_enemy_move;

    public GameObject GroundCheck;

    int AttackRandom;

    public bool AttackNow;

    bool AttackDownNow;

    public float AttackGODistance;

    public float PlayerToEnemyDistance;

    GameObject Player;
    // Start is called before the first frame update
    void Start()
    {
        anim = this.gameObject.GetComponent<Animator>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        ground_check_script = GroundCheck.GetComponent<GroundCheckScript>();
        Player = GameObject.FindWithTag("Player");
        knight_1_enemy_move = this.gameObject.GetComponent<Kngiht_1_EnemyMoveScript>();
    }

    // Update is called once per frame
    void Update()
    {
        rigid.WakeUp();
        PlayerToEnemyDistance = this.transform.position.x - Player.transform.position.x;
        
        if(Mathf.Abs(PlayerToEnemyDistance) < AttackGODistance){
            AttackGO = true;
        }
        if(AttackGO){
            if(AttackDownGo && !ground_check_script.Ground){
                rigid.AddForce(new Vector2(0, -10));
                anim.SetTrigger("AttackDown");
                
                AttackDownNow = true;
            }
            if(!AttackDownGo && !knight_1_enemy_move.Jump){
                Attack(attack_mode);
            }
        }
        if(AttackDownNow){
            ResetAttacks();
        }
        if(ground_check_script.Ground && AttackDownNow){
            StartCoroutine(SpeedChange(0.5f));
            
        }
    }

    public void Attack(AttackMode attackMode){

        if(AttackMode.Attack1 == attackMode){
            anim.SetTrigger("Attack1");
        }else if(AttackMode.Attack2 == attackMode){
            anim.SetTrigger("Attack2");
        }else if(AttackMode.Attack3 == attackMode){
            anim.SetTrigger("Attack3");

        }else if(AttackMode.AttackDown == attackMode){
            anim.SetTrigger("AttackDown");
        }
        AttackGO = false;
    }
    IEnumerator SpeedChange(float time){
        rigid.velocity = Vector2.zero;
        knight_1_enemy_move.JumpPermit = false;
        AttackDownNow = false;
        anim.SetBool("Walk", false);
        yield return new WaitForSeconds(time);
        knight_1_enemy_move.speed = knight_1_enemy_move.InitSpeed;
        knight_1_enemy_move.JumpPermit = true;

    }
    public void Attack1Start(){
        Attack1Object.isOn = true;
    }

    public void Attack2Start(){
        Attack2Object.isOn = true;
    }

    public void Attack3Start(){
        Attack3Object.isOn = true;
    }

    public void AttackDownStart(){
        AttackDownObject.isOn = true;
    }

    public void Attack1End(){
        attack_mode = AttackMode.Attack2;
    }
    public void Attack2End(){
        attack_mode = AttackMode.Attack3;
    }
    public void Attack3End(){
        attack_mode = AttackMode.Attack1;
    }


    public void AttacksStart(){
        AttackNow = true;
    }


    public void AttacksEnd(){
        AttackNow = false;

        Attack1Object.isOn = false;
        Attack2Object.isOn = false;
        Attack3Object.isOn = false;
    }

    public void ResetAttacks(){
        AttackNow = false;
        Attack1Object.isOn = false;
        Attack2Object.isOn = false;
        Attack3Object.isOn = false;
        attack_mode = AttackMode.Attack1;
    }
}
