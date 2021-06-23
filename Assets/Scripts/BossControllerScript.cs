using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class BossControllerScript : MonoBehaviour
{
    public bool EventCameraMode = false;

    public GameObject MainCamera;
    public GameObject EventCamera;
    public GameObject Boss;

    public GameObject BackGroundCamera;
    EnemyBossSimilarPlayerControllerScript enemy_boss_similar_player_controller;
    PlayerControllerScript playerController;
    ChaseToBossEventCamera chase_to_event_boss_camera;
    MainBGMScript main_bgm_script;
    public float TimeEventCamera;
    public float ColorChangeTime;

    float time;
    float time_2;

    private bool once = false;
    private bool once_2 = false;

    public Color32 BackGroundChangeColor32;

    public GameObject BackGroundImages;

    public bool Permit = true;

    // Start is called before the first frame update
    void Start()
    {
        enemy_boss_similar_player_controller = EnemyBossSimilarPlayerControllerScript.enemy_boss_controller;
        chase_to_event_boss_camera = EventCamera.GetComponent<ChaseToBossEventCamera>();

        playerController = GameObject.FindWithTag("Player").GetComponent<PlayerControllerScript>();
        main_bgm_script = GetComponent<MainBGMScript>();
        main_bgm_script.AudioChangeAndPlay(AudioMode.Init);
        playerController.PermitAll = true;
        enemy_boss_similar_player_controller.PermitAll = false;
        MainCamera = GameObject.FindWithTag("MainCamera");
        Permit = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (!Permit)
        {
            return;
        }
        time += Time.deltaTime;
        time_2 += Time.deltaTime;
        if(time_2 > ColorChangeTime)
        {
            if (!once)
            {
                foreach (Transform t in BackGroundImages.gameObject.transform)
                {
                    Debug.Log(t.gameObject);
                    t.gameObject.GetComponent<SpriteRenderer>().color = BackGroundChangeColor32;
                }
                once = true;
            }
        }
        if(time > TimeEventCamera)
        {
            enemy_boss_similar_player_controller.PermitAll = true;
            playerController.PermitAll = true;
            if (!once_2)
            {
                main_bgm_script.AudioChangeAndPlay(AudioMode.BossMode);
                once_2 = true;
            }
            MainCamera.SetActive(true);
            EventCamera.SetActive(false);

        }
        else
        {
            MainCamera.SetActive(false);
            EventCamera.SetActive(true);
            playerController.PermitAll = false;
            EventCamera.GetComponent<Camera>().backgroundColor = BackGroundChangeColor32;
            EventCamera.transform.position = Vector3.Lerp(EventCamera.transform.position, new Vector3(Boss.transform.position.x, Boss.transform.position.y + 1, EventCamera.transform.position.z), 0.01f);
        }
    }

    public void PositionPlayerEvent()
    {

    }
}
