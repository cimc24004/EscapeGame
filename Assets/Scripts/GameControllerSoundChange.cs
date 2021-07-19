using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameControllerSoundChange : MonoBehaviour
{
    [Header("PlayerSwordMan")]
        public AudioClip PlayerSwordManHurt;

        public AudioClip PlayerSwordManAttackHit;
        public AudioClip PlayerSwordManAttackNone;    

        public AudioClip PlayerSwordManGard;
        public AudioClip PlayerSwordManDead;

    [Header("PlayerGunMan")]
        public AudioClip PlayerGunManHurt;
        public AudioClip PlayerGunManAttackHit;
        public AudioClip PlayerGunManAttackNone;
        public AudioClip PlayerGunManDead;

    GameControllerScript game_controller_script;

    //Audio Objects

    GameObject GardSoundObject;
    GameObject AttackSoundObject;
    GameObject AttackedSoundObject;
    GameObject DeadSoundObject;
    GameObject HurtSoundObject;

    //AudioSource All

    AudioSource gard_source;
    AudioSource attacked_source;
    AudioSource dead_source;

    SoundChnageAttack sound_change_attack_script;
    // Start is called before the first frame update
    void Start()
    {
        game_controller_script = GameObject.FindWithTag("GameController").GetComponent<GameControllerScript>();
        
        GardSoundObject = game_controller_script.GardSoundObject;
        AttackSoundObject = game_controller_script.AttackSoundObject;
        DeadSoundObject = game_controller_script.DeadSoundObject;
        AttackedSoundObject = game_controller_script.AttackedSoundObject;

        gard_source = GardSoundObject.GetComponent<AudioSource>();
        dead_source = DeadSoundObject.GetComponent<AudioSource>();
        attacked_source = AttackedSoundObject.GetComponent<AudioSource>();

        sound_change_attack_script = AttackSoundObject.GetComponent<SoundChnageAttack>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ManSoundChangeGo(GameControllerScript.PlayerNowSkin player_now_skin)
    {
        if(player_now_skin == GameControllerScript.PlayerNowSkin.GunMan)
        {
            //GunMan


            gard_source.clip = null;
            sound_change_attack_script.AttackHit = PlayerGunManAttackHit;
            sound_change_attack_script.AttackNone = PlayerGunManAttackNone;
            dead_source.clip = PlayerGunManDead;
            attacked_source.clip = PlayerGunManHurt;
        }
        else if(player_now_skin == GameControllerScript.PlayerNowSkin.SwordMan)
        {
            //SwordMan

            gard_source.clip = PlayerSwordManGard;
            sound_change_attack_script.AttackHit = PlayerSwordManAttackHit;
            sound_change_attack_script.AttackNone = PlayerSwordManAttackNone;
            dead_source.clip = PlayerSwordManDead;
            attacked_source.clip = PlayerSwordManHurt;
        }
    }
}
