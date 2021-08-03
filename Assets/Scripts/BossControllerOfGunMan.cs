using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class BossControllerOfGunMan : MonoBehaviour
{
    GameObject Boss;
    public float ChaseToBossTime;
    public float GunHoldStartTime;
    GunBossMoveScript gun_boss_move;
    GunBossControllerScript gun_boss_controller;
    PlayerSwordManControllerScript player_controller;
    PlayerGunManControllerScript player_gun_man_controller;

    GameObject MainCamera;
    public GameObject EventCamera;
    float time;
    float time_2;

    bool once;
    bool hold_once;

    Camera Camera;

    GameObject MainBGM;

    public bool BossStart = false;
    // Start is called before the first frame update
    void Start()
    {
        Boss = GetComponent<BossControllerOfBossGet>().BossGet;
        gun_boss_controller = Boss.GetComponent<GunBossControllerScript>();
        player_controller = GameObject.FindWithTag("Player").GetComponent<PlayerSwordManControllerScript>();
        player_gun_man_controller = GameObject.FindWithTag("Player").GetComponent<PlayerGunManControllerScript>();
        gun_boss_move = Boss.GetComponent<GunBossMoveScript>();
        gun_boss_controller.PermitAll = true;
        if(!BossStart){
            gun_boss_move.MoveMode = false;
        }
        if(player_controller != null)
        {
            player_controller.PermitAll = false;
        }else if(player_gun_man_controller != null)
        {
            player_gun_man_controller.PermitAll = false;
        }

        MainCamera = GameObject.FindWithTag("MainCamera");
        Camera = MainCamera.GetComponent<Camera>();
        Camera.depth = -1;
        MainBGM = GameObject.FindWithTag("MainBGM");
    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;
        if(time > ChaseToBossTime && !once)
        {
            MainBGM.GetComponent<AudioPlayScript>().AudioPlayLoopBGM();
            Camera.depth = 1;
            EventCamera.GetComponent<ChaseToGunBossCameraScript>().ChaseMode = false;
            gun_boss_move.MoveMode = true;
            gun_boss_controller.GunHold = false;
            gun_boss_controller.GunAttackPermit = true;
            gun_boss_controller.PermitAll = true;
            if(player_controller != null)
            {
                player_controller.PermitAll = true;
            }else if(player_gun_man_controller != null)
            {
                player_gun_man_controller.PermitAll = true;
            }
            once = true;
        }
        else if(time < ChaseToBossTime)
        {
            time_2 += Time.deltaTime;
            if(time_2 > GunHoldStartTime && !hold_once)
            {
                gun_boss_controller.GunHoldAudioPlay();
                gun_boss_controller.GunAttackPermit = false;
                gun_boss_controller.GunHold = true;
                gun_boss_controller.GunAttack = false;
                hold_once = true;
                this.gameObject.GetComponent<BossInitStatusSet>().BodyTypeChange(RigidbodyType2D.Dynamic);
            }
        }
    }
    public IEnumerator SceneMove()
    {
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene("GameClear");
    }
}
