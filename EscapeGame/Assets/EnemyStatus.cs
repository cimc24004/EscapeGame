using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class EnemyStatus : MonoBehaviour
{
    private Animator anim;
    private CharactorMovePermit charactor_move_permit;
    public float Defense = 0;
    public bool Death;
    public float HP = 100;
    public float AttackPower = 1;
    public float DestroyWaitAfterDeath = 1;
    public UnityEvent AttackedEvent;
    private EnemyAttackController enemy_attack_controller;
    public GameObject HitEffect;
    public string HurtAnimation = "Hurt";
    public GameObject HpBarsOnSprite;
    [HideInInspector]
    public HpBarsOnSprite hp_bars_on_sprite_script;
    private bool DeathOnce;
    private EnemyMove enemy_move;
    // Start is called before the first frame update
    void Start()
    {
        anim = this.gameObject.GetComponent<Animator>();
        charactor_move_permit = this.gameObject.GetComponent<CharactorMovePermit>();
        enemy_attack_controller = this.gameObject.GetComponent<EnemyAttackController>();
        hp_bars_on_sprite_script = HpBarsOnSprite.GetComponent<HpBarsOnSprite>();
        enemy_move = this.gameObject.GetComponent<EnemyMove>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Death)
        {
            if (!DeathOnce)
            {
                charactor_move_permit.StopGO();
                anim.SetBool(enemy_move.MoveAnimationName, false);
                Debug.Log("DeathONCENONAKA!");
                anim.SetTrigger("Death");
                DeathOnce = true;
            }

        }
        if(enemy_move.MoveStartRange > enemy_move.EnemyToPlayerDistance)
        {
            HpBarsOnSprite.SetActive(true);
        }
        else
        {
            HpBarsOnSprite.SetActive(false);
        }
    }
    public void Attacked(float attacked)
    {
        if (Death)
        {
            return;
        }
        HitEffect.SetActive(true);
        AttackedEvent.Invoke();
        enemy_attack_controller.AttacksReset();
        float Damage = attacked - Defense;
        HP -= Damage;
        hp_bars_on_sprite_script.HPSet(HP);
        anim.SetTrigger(HurtAnimation);
        if(HP <= 0)
        {
            Death = true;
        }
    }
    public void Deaded()
    {
        Destroy(this.gameObject, DestroyWaitAfterDeath);
    }
}
