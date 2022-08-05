using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlashSkill
{
    public bool slash_pressed = false;
    public float slash_charge_start_measure_time_now = 0;
    public bool SlashAttackStartMode;
    public bool SlashChargeMode;
    public GameObject SlashAttackObject;
    public float slash_attack_start_measure_time_now = 0;
    public GameObject SlashChargeEffect;
    public Animator SlashChargeAnim;
    public AudioSource SlashChargeAudioSource;
    public AudioClip SlashChargeClip;
    public AudioClip SlashAttackAfterChargeClip;
    public float SlashChargeStartTime;
    public float SlashAttackStartTime;

    public float SlashAttackInstantiateTimeNow = 0;
    public float SlashAttackingWhileTimeNow = 0;

    public bool slash_charge_audio_play_once = false;
    public bool slash_attack_audio_play_once = false;
    public SoundBaseCreate slash_attack_audio_base;
}
