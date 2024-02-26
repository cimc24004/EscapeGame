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
    // Start is called before the first frame update
    void Start()
    {
        hit_effect_active = this.gameObject.GetComponent<HitEffectActiveScript>();
        GameController = GameObject.FindWithTag("GameController");
        player_status = this.gameObject.GetComponent<PlayerStatus>();
        player_input = GameController.GetComponent<PlayerInput>();
        charactor_move_permit = this.gameObject.GetComponent<CharactorMovePermit>();
        anim = this.gameObject.GetComponent<Animator>();
    }


    // Update is called once per frame
    void Update()
    {
        if (player_input.currentActionMap["Parry"].triggered)
        {
            if (ParryAnimationEnd)
            {
                anim.SetTrigger("Parry");
            }
        }
        if (!ParryAnimationEnd)
        {
            charactor_move_permit.stop_mode = true;
        }
        else
        {
            charactor_move_permit.stop_mode = false;
        }
        if (ParryEffectNow)
        {
            //パリィを敵に実行中。
            ParryEffectTimeWaitNow += Time.deltaTime;
            CharactorMovePermit charactor_move_permit = AttackMan.GetComponent<CharactorMovePermit>();
            charactor_move_permit.stop_mode = true;
            Debug.Log("ParryEffectNow=TRUE");
            if (player_status.ParryEffectTimeWait < ParryEffectTimeWaitNow)
            {
                charactor_move_permit.stop_mode = false;
                ParryReset();
            }
        }
    }
    public void GardAttacked(GameObject attack_man)
    {
        Debug.Log("GardAttacked");
        if (this.ParryMode)
        {
            Debug.Log("GardAttacked && ParryMode=TRUE");
            AttackMan = attack_man;
            ParryEffectNow = true;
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

    }
}
