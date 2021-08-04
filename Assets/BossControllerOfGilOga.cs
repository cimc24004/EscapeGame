using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossControllerOfGilOga : MonoBehaviour
{
    public GameObject GilOgaBoss;

    public GameObject GilOgaBoss_VoiceObject;
    GameObject MainCamera;
    GameObject Player;
    public GameObject EventCamera;

    public GameObject MainBGMObject;


    public AudioClip audio_1;
    public AudioClip audio_boss;
    CameraShakeScript camera_shake_script;
    ChaseToGunBossCameraScript chase_to_gun_boss_camera_script;

    [Header("揺れるカメラの設定")]
    public float shaking_camera_during_time;
    public float shaking_camera_magnitude;

    [Header("タイム系")]
    public float until_start_shaking;
    public float start_monster_voice_start;
    public float start_boss_fight;

    float time_1;
    float time_2;

    bool once;
    bool once_2;
    // Start is called before the first frame update
    void Start()
    {
        MainCamera = GameObject.FindWithTag("MainCamera");
        camera_shake_script = EventCamera.GetComponent<CameraShakeScript>();
        Player = GameObject.FindWithTag("Player");
        MainCamera.SetActive(false);
        EventCamera.SetActive(true);
        GameObject.FindWithTag("Boss").GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
        if(Player.GetComponent<PlayerMoveScript>() != null){
            Player.GetComponent<PlayerMoveScript>().PermitMove = false;
        }else if(Player.GetComponent<PlayerGunManMoveScript>() != null){
            Player.GetComponent<PlayerMoveScript>().PermitMove = false;
        }
        chase_to_gun_boss_camera_script = EventCamera.GetComponent<ChaseToGunBossCameraScript>();
        chase_to_gun_boss_camera_script.ChaseMode = true;
    }

    // Update is called once per frame
    void Update()
    {
        if(Player == null){
            Player = GameObject.FindWithTag("Player");
        }
        time_1 += Time.deltaTime;

        if(until_start_shaking < time_1){
            Debug.Log(Vector2.Distance(EventCamera.transform.position, chase_to_gun_boss_camera_script.Target.transform.position));
            Debug.Log("aaaaaaaaaaaaaaa-------------------------");
            if(Vector2.Distance(EventCamera.transform.position, chase_to_gun_boss_camera_script.Target.transform.position) < 4f){
                if(!once){
                    StartCoroutine(camera_shake_script.Shake(shaking_camera_during_time, shaking_camera_magnitude));
                    GilOgaBoss_VoiceObject.GetComponent<AudioPlayScript>().AudioChangeAndPlay(audio_1,0);
                    once = true;
                }
            }
            if(once){
                time_2 += Time.deltaTime;
            }
            if(start_boss_fight < time_2 && !once_2){
                MainBGMObject.GetComponent<AudioPlayScript>().AudioChangeAndPlay(audio_boss, 0);
                GameObject.FindWithTag("Boss").GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
                MainCamera.SetActive(true);
                EventCamera.SetActive(false);
                if(Player.GetComponent<PlayerMoveScript>() != null){
                    Player.GetComponent<PlayerMoveScript>().PermitMove = true;
                }else if(Player.GetComponent<PlayerGunManMoveScript>() != null){
                    Player.GetComponent<PlayerMoveScript>().PermitMove = true;
                }
                once_2 = true;
            }

        }
    }
}
