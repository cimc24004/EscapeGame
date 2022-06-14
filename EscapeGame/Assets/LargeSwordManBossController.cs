using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LargeSwordManBossController : MonoBehaviour
{
    public GameObject AttackCollider_1;
    public GameObject AttackCollider_2;
    public GameObject AttackCollider_3_Air;
    public bool AttackingStart = false;
    public bool AttackEnd = true;
    public float NextAttackWaitTime = 1;
    private float NextAttackWaitTimeNow = 0;
    private string AttackMode = null;
    private AttackColliderGetScript attack_collider_get_script;
    private SoundsController sounds_controller;
    private AudioSource audio_source;
    private Animator anim;
    private float TimeWaitToAttackEnd;
    private bool TimeWaitToAttackEndMode;
    private float TimeWaitToAttackEndNow;
    // Start is called before the first frame update
    void Start()
    {
        attack_collider_get_script = this.gameObject.GetComponent<AttackColliderGetScript>();
        sounds_controller = this.gameObject.GetComponent<SoundsController>();
        audio_source = this.gameObject.GetComponent<AudioSource>();
        anim = this.gameObject.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (AttackingStart && AttackEnd)
        {
            AttackMode = $"Attack_{Random.Range(1,3)}";
            Debug.Log(AttackMode);
            anim.SetTrigger(AttackMode);
            AttackingStart = false;
            NextAttackWaitTimeNow = 0;
        }
        if (TimeWaitToAttackEndMode && !AttackEnd)
        {
            TimeWaitToAttackEndNow += Time.deltaTime;
            if (TimeWaitToAttackEnd < TimeWaitToAttackEndNow)
            {
                TimeWaitToAttackEndMode = false;
                AttackAnimationEnd();
            }
        }
    }
    public void AttackStart()
    {
        AttackEnd = false;
        TimeWaitToAttackEnd = AnimatorPlus.GetAnimationClipLength(anim, AttackMode);
        TimeWaitToAttackEndMode = true;
    }
    public void AttackMiddle()
    {
        if (AttackMode == "Attack_1")
        {
            AttackCollider_1.gameObject.SetActive(true);
        }
        else if (AttackMode == "Attack_2")
        {
            AttackCollider_2.gameObject.SetActive(true);
        }
        else if (AttackMode == "Attack_Air")
        {
            AttackCollider_3_Air.gameObject.SetActive(true);
        }
        if (attack_collider_get_script.AttackColliderMode)
        {
            audio_source.PlayOneShot(sounds_controller.audios["AttackHit"]);
        }
        else
        {
            audio_source.PlayOneShot(sounds_controller.audios["AttackNone"]);
        }
    }
    public void AttackAnimationEnd()
    {
        AttackEnd = true;
        AttackCollider_1.SetActive(false);
        AttackCollider_2.SetActive(false);
        AttackCollider_3_Air.SetActive(false);
    }
}
