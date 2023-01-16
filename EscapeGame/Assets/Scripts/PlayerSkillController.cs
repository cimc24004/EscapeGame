using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Sirenix.OdinInspector;

public class PlayerSkillController : SerializedMonoBehaviour
{
    //プレイヤースキルの動きをやる
    private PlayerProController player_controller;
    private PlayerProMove player_pro_move;
    private PlayerInput player_input;
    private GameObject game_controller;
    public SlashSkill slash_skill;
    private Animator anim;
    private CharactorMovePermit player_move_permit;
    private void Start()
    {
        player_controller = this.gameObject.GetComponent<PlayerProController>();
        player_pro_move = this.gameObject.GetComponent<PlayerProMove>();
        game_controller = GameObject.FindWithTag("GameController");
        player_input = game_controller.GetComponent<PlayerInput>();
        anim = this.gameObject.GetComponent<Animator>();
        player_move_permit = this.gameObject.GetComponent<CharactorMovePermit>();
    }

    private void Update()
    {
        if (player_input.currentActionMap["Attack"].WasPressedThisFrame())
        {
            slash_skill.slash_pressed = true;
        }
        if (player_input.currentActionMap["Attack"].WasReleasedThisFrame())
        {
            slash_skill.slash_pressed = false;
        }
        if (slash_skill.slash_pressed)
        {
            slash_skill.slash_charge_start_measure_time_now += Time.deltaTime;
            if(slash_skill.slash_charge_start_measure_time_now > slash_skill.SlashChargeStartTime)
            {
                //ためるモーションに入る。
                slash_skill.SlashChargeEffect.gameObject.SetActive(true);
                if (!slash_skill.slash_charge_audio_play_once)
                {
                    player_move_permit.StopGO();
                    slash_skill.SlashChargeAudioSource.clip = slash_skill.SlashChargeClip;
                    slash_skill.SlashChargeAudioSource.Play();
                    slash_skill.slash_charge_audio_play_once = true;
                }
                slash_skill.SlashChargeMode = true;
            }

            if (slash_skill.SlashChargeMode)
            {
                anim.SetBool("SlashCharge", true);
                //slash_skill.slash_audio_play_once = false;
                slash_skill.slash_attack_start_measure_time_now += Time.deltaTime;
                if (slash_skill.slash_attack_start_measure_time_now > slash_skill.SlashAttackStartTime)
                {
                    //if (!slash_skill.slash_audio_play_once)
                    //{
                    //    slash_skill.SlashChargeAudioSource.Play();
                    //    slash_skill.slash_audio_play_once = true;
                    //}
                    //ためてから２秒たったらスラッシュ攻撃を開始できるようにする あとはマウスをはなすだけ！！
                    slash_skill.SlashAttackStartMode = true;
                    slash_skill.SlashChargeMode = false;
                }
            }
        }
        else
        {
            if (slash_skill.SlashAttackStartMode)
            {
                //スラッシュ攻撃の実行(キーを話したら)
                slash_skill.SlashAttackInstantiateTimeNow += Time.deltaTime;
                slash_skill.SlashAttackingWhileTimeNow += Time.deltaTime;
                if (!slash_skill.slash_attack_audio_play_once)
                {
                    anim.SetTrigger("Attack2");
                    slash_skill.slash_attack_audio_base.audio_clip = slash_skill.SlashAttackAfterChargeClip;
                    slash_skill.slash_attack_audio_base.DestroyTime = 2;
                    slash_skill.slash_attack_audio_base.Create();
                    slash_skill.slash_attack_audio_play_once = true;
                }
                if (slash_skill.SlashAttackInstantiateTimeNow > 0.1f)
                {
                    GameObject slash = Instantiate(slash_skill.SlashAttackObject, this.transform.position, Quaternion.identity);
                    SlashAttackScript slash_attack_script = slash.GetComponent<SlashAttackScript>();
                    slash_attack_script.Direction = player_pro_move.DirectionX;
                    slash.transform.rotation = Quaternion.Euler(75.85f, 0, 0);

                    slash_skill.SlashAttackInstantiateTimeNow = 0;
                }
                if(slash_skill.SlashAttackingWhileTimeNow > 1)
                {
                    player_move_permit.MoveGO();
                    slash_skill.SlashAttackStartMode = false;
                }
            }
            else
            {
                slash_skill.slash_attack_audio_play_once = false;
                slash_skill.slash_charge_audio_play_once = false;
                slash_skill.SlashAttackingWhileTimeNow = 0;
                slash_skill.SlashAttackInstantiateTimeNow = 0;
                slash_skill.slash_charge_start_measure_time_now = 0;
                slash_skill.slash_attack_start_measure_time_now = 0;
                slash_skill.SlashChargeMode = false;
            }
            slash_skill.SlashChargeEffect.gameObject.SetActive(false);
            anim.SetBool("SlashCharge", false);

        }
    }


}
