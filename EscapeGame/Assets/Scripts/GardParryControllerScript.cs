using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public class GardParryControllerScript : MonoBehaviour
{
    public bool ParryAnimationEnd = true;
    public bool ParryMode;
    public float ParryEffectTimeWaitNow = 0;
    HitEffectActiveScript hit_effect_active;
    private PlayerInput player_input;
    private PlayerStatus player_status;
    private Animator anim;
    private GameObject GameController;
    private CharactorMovePermit charactor_move_permit;
    private bool ParryEffectNow;
    private GameObject AttackMan;
    private float TimeScaleActionTimeNowAfterParry;
    public GameObject gard_effect;
    public GameObject parry_effect;
    public AudioSource GardSound;
    public AudioSource ParrySound;
    private CameraShakeScript camera_shake_script;
    private SteminaValueSet stemina_value_set;
    private bool StopOnce;
    private bool MoveOnce;
    // Start is called before the first frame update
    void Start()
    {
        hit_effect_active = this.gameObject.GetComponent<HitEffectActiveScript>();
        GameController = GameObject.FindWithTag("GameController");
        player_status = this.gameObject.GetComponent<PlayerStatus>();
        camera_shake_script = Camera.main.gameObject.GetComponent<CameraShakeScript>();
        player_input = GameController.GetComponent<PlayerInput>();
        charactor_move_permit = this.gameObject.GetComponent<CharactorMovePermit>();
        anim = this.gameObject.GetComponent<Animator>();
        stemina_value_set = this.gameObject.GetComponent<SteminaValueSet>();
    }


    // Update is called once per frame
    void Update()
    {
        if (player_input.currentActionMap["Parry"].triggered)
        {
            if (ParryAnimationEnd && player_status.SteminaCheck(stemina_value_set.stemina_value["GardAttacked"]))
            {
                anim.SetTrigger("Parry");
            }
        }
        if (!ParryAnimationEnd)
        {
            if (!StopOnce)
            {
                charactor_move_permit.StopGO();
                StopOnce = true;
            }
            MoveOnce = false;
        }
        else
        {
            if (!MoveOnce)
            {
                charactor_move_permit.MoveGO();
                MoveOnce = true;
            }
            StopOnce = false;
        }
        if (ParryEffectNow && AttackMan != null)
        {
            //パリィを敵に実行中。
            ParryEffectTimeWaitNow += Time.deltaTime;
            TimeScaleActionTimeNowAfterParry += Time.deltaTime;
            Time.timeScale = 0.5f;
            if (TimeScaleActionTimeNowAfterParry > 0.6f)
            {
                Time.timeScale = 1;
            }
            CharactorMovePermit charactor_move_permit = AttackMan.GetComponent<CharactorMovePermit>();
            Debug.Log(AttackMan);
            Debug.Log(charactor_move_permit);
            charactor_move_permit.StopGO();
            if (player_status.ParryEffectTimeWait < ParryEffectTimeWaitNow)
            {
                charactor_move_permit.MoveGO();
                ParryReset();
            }
        }
    }
    public void GardAttacked(GameObject attack_man)
    {
        Debug.Log("GardAttacked----------- + " + attack_man);
        if (this.ParryMode)
        {
            player_status.SteminaRangeSet(stemina_value_set.stemina_value["GardParry"]);
            parry_effect.SetActive(true);
            StartCoroutine(camera_shake_script.Shake(0.1f, 0.7f));
            ParrySound.Play();
            AttackMan = attack_man;
            ParryEffectNow = true;
        }
        else
        {
            player_status.SteminaRangeSet(stemina_value_set.stemina_value["GardAttacked"]);
            StartCoroutine(camera_shake_script.Shake(0.05f, 0.5f));
            GardSound.Play();
            gard_effect.SetActive(true);
        }
    }
    public void ParryAnimationEndAction()
    {
        ParryMode = true;
        ParryAnimationEnd = true;
    }
    public void ParryFalse()
    {
        ParryMode = false;
    }
    public void ParryAnimationStartAction()
    {
        ParryAnimationEnd = false;
    }
    public void ParryReset()
    {
        ParryMode = false;
        AttackMan = null;
        ParryEffectNow = false;
        ParryEffectTimeWaitNow = 0;
        ParryAnimationEnd = true;
        TimeScaleActionTimeNowAfterParry = 0;
    }
}
