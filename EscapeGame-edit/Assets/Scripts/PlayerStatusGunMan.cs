using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;
public class PlayerStatusGunMan : MonoBehaviour
{


    public Image ImageHPInto;
    public Image ImageSpecialInto;
    Slider sliderHP;
    Slider sliderSpecialAttack;
    public float HP;
    public float Attack;
    public float AttackUp;
    public float SpecialAttackIncreaseTime;
    public float SpecialAttackIncreaseTimeForIncreaseGeji;
    public float SpecialAttackDecreaseTime;
    public float SpecialAttackDecreaseTimeForDecreaseGeji;
    public float SpecialAttackRange;


    public Vector2 KnockPower;
    public Vector2 Attack_fire_KnockPower;
    Animator anim;
    Rigidbody2D rigid;
    bool once = true;
    public bool animation_mode = false;
    public bool Attacked_mode;
    PlayerGunManControllerScript player_controller_script;
    GameControllerScript game_controller_script;
    PlayerGunManMoveScript player_move_script;
    GameObject AttackedSoundObject;
    GameObject DeadSoundObject;
    GameObject GameController;
    AudioPlayScript audio_play_script;
    public bool SpecialAttackMode = false;
    public bool SpecialAttackPermit = true;

    public float InitAttack;
    private Vector2 KnockPower_hi = Vector2.zero;

    public float DeadTransformPositionY;
    public bool Bullet;

    public float Defense;

    public float Attack_fire;

    AttackColliderEvent attack_colider_event;

    public GameObject[] AttackColiders;
    // Start is called before the first frame update
    void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        player_controller_script = this.gameObject.GetComponent<PlayerGunManControllerScript>();
        GameController = GameObject.FindWithTag("GameController");
        game_controller_script = GameController.GetComponent<GameControllerScript>();

        ImageHPInto = game_controller_script.ImageHPInto;
        ImageSpecialInto = game_controller_script.ImageSpecialInto;

        AttackedSoundObject = game_controller_script.AttackedSoundObject;
        DeadSoundObject = game_controller_script.DeadSoundObject;
        InitAttack = Attack;
        player_move_script = this.gameObject.GetComponent<PlayerGunManMoveScript>();

        SpecialAttackRange = 100;

        GameObject parent_collider = player_controller_script.Attack1ColliderObject.transform.parent.gameObject;
        foreach(GameObject collider_event in AttackColiders){
            AttackColliderEvent attack_collider_script = collider_event.GetComponent<AttackColliderEvent>();
            attack_collider_script.KnockPower = KnockPower;
            attack_collider_script.Attack = Attack;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!player_controller_script.PermitAll)
        {
            return;
        }
        float timeNow = Time.deltaTime;
        ImageHPInto.fillAmount = HP / 100.0f;
        ImageSpecialInto.fillAmount = SpecialAttackRange / 100.0f;
        ImageHPInto.DOFillAmount(HP / 100.0f, 0.1f).SetEase(Ease.Linear);
        ImageHPInto.DOFillAmount(SpecialAttackRange / 100.0f, 0.1f).SetEase(Ease.Linear);
        if(AttackedSoundObject == null)
        {
            AttackedSoundObject = game_controller_script.AttackedSoundObject;
        }
        if(DeadSoundObject == null)
        {
            DeadSoundObject = game_controller_script.DeadSoundObject;
        }

        if (HP > 0)
        {
            if (this.transform.position.y < DeadTransformPositionY)
            {
                Attacked(2f, new Vector2(0, 0));
            }
        }
        if (player_controller_script.Dead || player_move_script.RollMode)
        {
            return;
        }
    }


    public void HPSet(float HP)
    {
        if (HP > 0)
        {
            this.HP = HP;
            sliderHP.value = this.HP / 100.0f;
        }
    }
    public void Attacked(float down, Vector2 KnockPower)
    {

        if (player_controller_script.Dead || player_move_script.RollMode)
        {
            return;
        }
        Attacked_mode = true;
        if (HP > 0)
        {
            HP -= (down);
            if (HP <= 0)
            {
                //死んだら？
                if (once)
                {
                    Debug.Log("Death!!!!!!!!!!!!!!!!!!!!!!!!!");
                    audio_play_script = DeadSoundObject.GetComponent<AudioPlayScript>();
                    //死んだときのイベントを書く
                    anim.SetTrigger("Death");

                    player_controller_script.Dead = true;
                    player_controller_script.PermitAll = false;
                    audio_play_script.AudioPlay(0f);
                    player_controller_script.ResetAttacks();
                    StartCoroutine(SceneMoveTimeWait(1.5f));
                    once = false;
                }
            }
            if (!animation_mode)
            {
                audio_play_script = AttackedSoundObject.GetComponent<AudioPlayScript>();
                player_controller_script.ResetAttacks();
                animation_mode = true;
                anim.SetTrigger("Hurt");
                StartCoroutine(AnimationTimeChange());
                DamageEvent();
                rigid.AddForce(new Vector2(-1 * this.transform.localScale.x * KnockPower.x, KnockPower.y));
            }
        }
        else
        {
            //死んだら
            if (once)
            {
                Debug.Log("Death!!!!!!!!!!!!!!!!!!!!!!!!!");
                audio_play_script = DeadSoundObject.GetComponent<AudioPlayScript>();
                //死んだときのイベントを書く
                player_controller_script.Dead = true;
                player_controller_script.PermitAll = false;
                //anim.SetBool("Dead", true);
                anim.SetTrigger("Death");
                audio_play_script.AudioPlay(0f);
                player_controller_script.ResetAttacks();
                StartCoroutine(SceneMoveTimeWait(1.5f));
                once = false;
            }
        }

    }

    public void SliderAttackSpecialSet(float value)
    {
        SpecialAttackRange += value * 100;
        if (SpecialAttackRange >= 100)
        {
            SpecialAttackRange = 100;
            player_controller_script.time = 0;
            SpecialAttackPermit = true;
        }
    }

    public void SliderAttackDownSpecialSet(float value)
    {
        SpecialAttackRange -= value * 100;
        if (SpecialAttackRange <= 0)
        {
            //スペシャル攻撃モードがオフになったら
            SpecialStatusReset();
            player_controller_script.time_2 = 0;
            SpecialAttackRange = 0;
            SpecialAttackMode = false;
        }
    }
    public void SpecialStatusReset()
    {
        Attack = InitAttack;
        player_move_script.speed = player_move_script.speedInit;
        this.gameObject.GetComponent<SpriteRenderer>().material.SetColor("_Color", player_controller_script.Myinitcolor);
    }
    public void AnimationModeChange()
    {
        //animation_mode = false;
    }

    public IEnumerator AnimationTimeChange()
    {
        yield return new WaitForSeconds(0.5f);
        animation_mode = false;
    }

    IEnumerator SceneMoveTimeWait(float Time)
    {
        yield return new WaitForSeconds(Time);
        SceneManager.LoadScene("GameOver");
    }

    public void DamageEvent()
    {
        if (!player_controller_script.Attack1 && player_controller_script.AttackEnd)
        {
            player_controller_script.ResetAttacks();
        }
    }

    public void StaticGo()
    {
        rigid.bodyType = RigidbodyType2D.Static;
    }
}
