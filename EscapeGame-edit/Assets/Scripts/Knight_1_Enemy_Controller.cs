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

    public bool AttackDownNow;

    public float AttackGODistance;

    public float JumpGODisntace;

    public float PlayerToEnemyDistance;

    public float AttackDownPower;

    public float RandomGOTime;

    public bool AttackPermit = true;

    GameObject Player;

    AttackColliderEvent attack_collider_event_AttackDown;

    int AttackDownGoRandom;

    float random_time_now;

    bool sound_on_once;
    bool sound_on_once_2;


    public GameObject AttackSoundObject;

    AudioSource attack_sound_source;

    AudioPlayScript audio_play_script_attack_sound;

    AttackColliderGetScript attack_collider_get_script;

    SoundChnageAttack sound_change_attack;

    SoundsController sounds_controller;

    float wait_attack_now = 0;

    // Start is called before the first frame update
    void Start()
    {
        anim = this.gameObject.GetComponent<Animator>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        ground_check_script = GroundCheck.GetComponent<GroundCheckScript>();
        Player = GameObject.FindWithTag("Player");
        attack_collider_event_AttackDown = AttackDownObject.GetComponent<AttackColliderEvent>();
        knight_1_enemy_move = this.gameObject.GetComponent<Kngiht_1_EnemyMoveScript>();
        sound_change_attack = this.gameObject.GetComponent<SoundChnageAttack>();

        attack_collider_event_AttackDown.Attack = AttackDownPower;
        attack_sound_source = AttackSoundObject.GetComponent<AudioSource>();
        audio_play_script_attack_sound = AttackSoundObject.GetComponent<AudioPlayScript>();
        sounds_controller = this.gameObject.GetComponent<SoundsController>();
        attack_collider_get_script = this.gameObject.GetComponent<AttackColliderGetScript>();
    }

    // Update is called once per frame
    void Update()
    {
        rigid.WakeUp();
        if(Player == null){
            Player = GameObject.FindWithTag("Player");
        }
        PlayerToEnemyDistance = this.transform.position.x - Player.transform.position.x;
        
        if(Mathf.Abs(PlayerToEnemyDistance) < AttackGODistance){
            AttackGO = true;
        }

        if(Mathf.Abs(PlayerToEnemyDistance) < JumpGODisntace){
            random_time_now += Time.deltaTime;
            if(random_time_now > RandomGOTime){
                Debug.Log("aaaaaaaaaaaaaaaaaaaaaaaaaaaa");
                AttackDownGoRandom = Random.Range(0, 3);
                if(AttackDownGoRandom == 0){
                    knight_1_enemy_move.Jump = true;
                }
                random_time_now = 0;
            }

        }
        if(AttackGO && AttackPermit){
            if(AttackDownGo && !ground_check_script.Ground){
                rigid.AddForce(new Vector2(0, -1));
                anim.SetTrigger("AttackDown");
                anim.SetBool("Walk", false);
                knight_1_enemy_move.VectorEnemyToPlayer = 0.5f;
                if(!sound_on_once){
                    attack_sound_source.PlayOneShot(sounds_controller.audios["AttackDownNow"]);
                    sound_on_once = true;

                }
                AttackDownNow = true;
            }
            if(!AttackDownGo && !knight_1_enemy_move.Jump){
                Attack(attack_mode);
            }
            AttackGO = false;
        }

        if(AttackDownNow){
            ResetAttacks();
        }

        if(!AttackDownGo){
            sound_on_once = false;
            sound_on_once_2 = false;
        }

        if(ground_check_script.Ground && AttackDownNow){
            wait_attack_now += Time.deltaTime;
            if(wait_attack_now > 1){
                if(!sound_on_once_2){
                    attack_sound_source.PlayOneShot(sounds_controller.audios["AttackDownLift"]);
                    attack_sound_source.PlayOneShot(sounds_controller.audios["AttackDownLift_2"]);
                }
                sound_on_once_2 = true;
                knight_1_enemy_move.VectorEnemyToPlayer = knight_1_enemy_move.InitVectorEnemyToPlayer;
                StartCoroutine(SpeedChange(0.5f));
            }

        }
        if(!AttackDownNow){
            wait_attack_now = 0;
        }

        AttackDownObject.isOn = AttackDownNow;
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
        AttackDownGo = false;
        AttackDownNow = false;
        AttackPermit = false;
        anim.SetBool("Walk", false);
        yield return new WaitForSeconds(time);
        knight_1_enemy_move.speed = knight_1_enemy_move.InitSpeed;
        knight_1_enemy_move.JumpPermit = true;
        AttackPermit = true;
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
        if(attack_collider_get_script.AttackColliderMode){
            audio_play_script_attack_sound.AudioChangeAndPlay(sound_change_attack.AttackHit, 0);
            attack_collider_get_script.AttackColliderMode = false;
        }else{
            audio_play_script_attack_sound.AudioChangeAndPlay(sound_change_attack.AttackNone, 0);
        }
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
