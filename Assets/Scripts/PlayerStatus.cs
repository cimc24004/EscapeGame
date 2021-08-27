using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;
public class PlayerStatus : MonoBehaviour
{
    public Image ImageHPInto;
    public Image ImageSpecialInto;
    public float HP;
    public float Attack;
    public float BigAttackPower;

    public float AttackUp;
    public float SpecialAttackIncreaseTime;
    public float SpecialAttackIncreaseTimeForIncreaseGeji;
    public float SpecialAttackDecreaseTime;
    public float SpecialAttackDecreaseTimeForDecreaseGeji;
    public float SpecialAttackRange;


    public Vector2 KnockPower;
    Animator anim;
    Rigidbody2D rigid;
    bool once = true;
    public bool animation_mode = false;
    public bool Attacked_mode;
    PlayerSwordManControllerScript player_controller_script;
    GameControllerScript game_controller_script;
    PlayerMoveScript player_move_script;
    GameObject GardSoundObject;
    GameObject AttackedSoundObject;
    GameObject DeadSoundObject;
    GameObject GameController;
    float timeSeconds = 2f;
    AudioPlayScript audio_play_script;
    public bool SpecialAttackMode = false;
    public bool SpecialAttackPermit = true;

    public float InitAttack;
    private Vector2 KnockPower_hi = Vector2.zero;

    public float Defense;
    public bool BlockDefenseHere;
    public float DeadTransformPositionY;
    public bool Bullet;

    public bool NextAttackedNone;

    public GameObject[] AttackColiders;
    // Start is called before the first frame update
    void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        player_controller_script = GetComponent<PlayerSwordManControllerScript>();
        GameController = GameObject.FindWithTag("GameController");
        game_controller_script = GameController.GetComponent<GameControllerScript>();
        GardSoundObject = game_controller_script.GardSoundObject;
        AttackedSoundObject = game_controller_script.AttackedSoundObject;
        DeadSoundObject = game_controller_script.DeadSoundObject;
        InitAttack = Attack;
        player_move_script = this.gameObject.GetComponent<PlayerMoveScript>();
        ImageHPInto = game_controller_script.ImageHPInto;
        ImageSpecialInto = game_controller_script.ImageSpecialInto;
        SpecialAttackRange = 100;
        
        GameObject parent_collider = player_controller_script.Attack1ColliderObject.transform.parent.gameObject;

        foreach(GameObject collider_event in AttackColiders){
            AttackColliderEvent attack_collider_event_script = collider_event.GetComponent<AttackColliderEvent>();

            attack_collider_event_script.Attack = Attack;
            attack_collider_event_script.KnockPower = KnockPower;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(GardSoundObject == null)
        {
            GardSoundObject = game_controller_script.GardSoundObject;
        }
        if(AttackedSoundObject == null)
        {
            AttackedSoundObject = game_controller_script.AttackedSoundObject;
        }
        if(DeadSoundObject == null)
        {
            DeadSoundObject = game_controller_script.DeadSoundObject;
        }
        if(ImageHPInto == null)
        {
            ImageHPInto = game_controller_script.ImageHPInto;
        }
        float timeNow = Time.deltaTime;
        // ImageHPInto.fillAmount = HP / 100.0f;
        ImageSpecialInto.DOFillAmount(SpecialAttackRange / 100.0f, 0.1f).SetEase(Ease.Linear);
        if (HP > 0)
        {
            if(this.transform.position.y < DeadTransformPositionY)
            {
                Attacked(2f, new Vector2(0,0));
            }
        }
        if (player_controller_script.Dead || player_move_script.RollMode)
        {
            return;
        }
    }
    public void GardAttacked(float Vector, Vector2 KnockedPower)
    {
        if (player_controller_script.Dead || player_move_script.RollMode)
        {
            return;
        }
        audio_play_script = GardSoundObject.GetComponent<AudioPlayScript>();
        Debug.Log("PlayerStatusのGardAttacked通ってます。　BlockDefenseHereは:" + BlockDefenseHere);
        if (BlockDefenseHere)
        {
            NextAttackedNone = true;
            Debug.Log("GardAttacked Vector: " + Vector + "," + "KnockedPowerX: " + KnockedPower.x);
            Debug.Log("AddForceX: " + Vector * KnockedPower.x);
            rigid.velocity = (new Vector2(Vector * KnockedPower.x, KnockedPower.y));
            StartCoroutine(ResetVelocity());
            audio_play_script.AudioPlay(0.5f);
            //BlockDefenseHere = false;
            //攻撃受けてるとき、ガードしていたら
        }
    }

    public void HPSet(float HP)
    {
        if(HP > 0)
        {
            this.HP = HP;
           // sliderHP.value = this.HP / 100.0f;
        }
    }
    public void Attacked(float down, Vector2 KnockPower)
    {
        //player_controller_script.StorePermit = false;
        StartCoroutine(TimeWaitAttacked(down, KnockPower));
        BlockDefenseHere = false;
    }

    public IEnumerator TimeWaitAttacked(float down, Vector2 KnockPower){
        yield return null;
        if (player_controller_script.Dead || player_move_script.RollMode)
        {
            yield break;
        }
        if(NextAttackedNone == true){
            Debug.Log("NextAttackedNOne");
            NextAttackedNone = false;
            yield break;
        }
        Attacked_mode = true;
        Debug.Log("攻撃を受けました!! Attacked関数 NextAttackedNoneは: " + NextAttackedNone);
        Debug.Log("攻撃を受けました!! Attacked関数  BlockDefenseHereは: " + BlockDefenseHere);
        if (!BlockDefenseHere)
        {
            HP -= (down);
        }
        else
        {
            Debug.Log("BlockDefenseHereがTrueとなっています。 From PlayerStautsのAttacked");
            HP -= 0;
            //GardAttacked(this.transform.localScale.x * -1);
            //GardAttacked(this.transform.localScale.x);
            //BlockDefenseHere = false;
            yield break;
        }
        // player_move_script.RollMode = false;
        if (HP > 0)
        {

            if(HP <= 0)
            {
                //死んだら？
                if (once)
                {
                    audio_play_script = DeadSoundObject.GetComponent<AudioPlayScript>();
                    //死んだときのイベントを書く
                    player_controller_script.Dead = true;
                    anim.SetTrigger("Death");
                    rigid.bodyType = RigidbodyType2D.Static;
                    audio_play_script.AudioPlay(0f);
                    player_controller_script.ResetAttacks();
                    StartCoroutine(SceneMoveTimeWait(1.5f));
                    once = false;
                }
            }
            if (!animation_mode)
            {
                //ダメージを食らう
                audio_play_script = AttackedSoundObject.GetComponent<AudioPlayScript>();
                //player_controller_script.ResetAttacks();
                animation_mode = true;
                player_controller_script.BlockPermit = false;
                anim.SetTrigger("Hurt");
                player_controller_script.ResetAttacks();
                player_controller_script.BlockPermit = true;
                
                StartCoroutine(AnimationTimeChange());
                rigid.AddForce(new Vector2(-1 * this.transform.localScale.x * KnockPower.x, KnockPower.y));
            }
        }
        else
        {
            Debug.Log("You are deadx!!!!222");

            //死んだら
            if (once)
            {
                audio_play_script = DeadSoundObject.GetComponent<AudioPlayScript>();
                //死んだときのイベントを書く
                player_controller_script.Dead = true;
                anim.SetTrigger("Death");
                rigid.bodyType = RigidbodyType2D.Static;
                audio_play_script.AudioPlay(0f);
                player_controller_script.ResetAttacks();
                StartCoroutine(SceneMoveTimeWait(1.5f));
                once = false;
            }
        }
        ImageHPInto.DOFillAmount(HP / 100.0f, 0.1f).SetEase(Ease.Linear);
    }

    public void SliderAttackSpecialSet(float value)
    {
        SpecialAttackRange += value * 100;
        if(SpecialAttackRange >= 100)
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
    public IEnumerator ResetVelocity(){
        yield return new WaitForSeconds(0.1f);
        Debug.Log("ResetVelcityしたいよおおおおおおおおおおおおおおお-----!!!!!!!!!!");
        rigid.velocity = Vector2.zero;
        rigid.angularVelocity = 0;
    }
    public IEnumerator AnimationTimeChange()
    {
        yield return new WaitForSeconds(0.5f);
        player_controller_script.time_now_big_attack = 0;
        animation_mode = false;
        yield return null;
    }

    IEnumerator SceneMoveTimeWait(float Time)
    {
        yield return new WaitForSeconds(Time);
        SceneManager.LoadScene("GameOver");
    }
}
