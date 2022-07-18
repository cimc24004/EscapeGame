using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System;
public class SceneMoveScript : SerializedMonoBehaviour
{
    [Header("Scene名")]
    public string SceneName;
    [Header("Scene移動した後どこに移動するか。 Objectを指定")]
    public string TargetVectorObjectName;
    public bool FadeOut;

    public enum SceneMoveMode
    {
        Start,
        Collision,
        CollisionAndKey,
        OnClick,

        Event
    }
    public SceneMoveMode scene_move_mode;
    public KeyCode MoveKey;

    public Vector2 SceneMoveToPosition;

    public bool collision_mode = false;

    public GameObject PlayerPrefab;


    public CanvasGroup TargetCanvasGroup;


    public float FadeOutTime;

    public float SceneMoveTimeAfterFadeOut;

    private bool once;
    private bool KeyCollisionOnce;

    public UnityEvent EventsSameSceneMove;

    private GameControllerScript game_controller_script;
    private GameObject GameController;
    private bool PlayerStop = true;

    private StageControlScript stage_control;
    private SceneManagerScript scene_manager_script;
    // Start is called before the first frame update
    void Start()
    {
        SceneManager.sceneLoaded += SceneLoaded;
        if(scene_move_mode == SceneMoveMode.Start)
        {

            SceneMove();
        }
        collision_mode = false;
        GameController = GameObject.FindWithTag("GameController");
        if(GameController != null){
            game_controller_script = GameController.GetComponent<GameControllerScript>();
            stage_control = GameController.GetComponent<StageControlScript>();
            scene_manager_script = GameController.GetComponent<SceneManagerScript>();
        }
        if(SceneManager.GetActiveScene().name == "GameOver")
        {
            if(scene_manager_script.BeforeSavedPlaceName.SavePlaceName == null || scene_manager_script.BeforeSavedPlaceName.SceneName == null)
            {
                //もしセーブしてなかった場合
                this.SceneName = "Stage1"; //最初のステージにする。
            }
            else
            {
                //ゲームオーバーになったら 前回セーブした場所に飛ばせるようにセットしておく。
                this.SceneName = scene_manager_script.BeforeSavedPlaceName.SceneName;
                this.TargetVectorObjectName = scene_manager_script.BeforeSavedPlaceName.SavePlaceName;
            }

        }
        StartCoroutine(CountFlameWait(1, () => {
            collision_mode = false;
        }));
    }


    // Update is called once per frame
    void Update()
    {
        if(collision_mode && scene_move_mode == SceneMoveMode.CollisionAndKey)
        {
            if (Input.GetKeyDown(MoveKey) && !KeyCollisionOnce)
            {
                
                SceneMove();
                KeyCollisionOnce = true;
                collision_mode = false;
            }
        }
    }
    public void OnClick()
    {
        if (SceneMoveMode.OnClick == scene_move_mode)
        {
            SceneMove();

        }
    }
    public void SceneMove()
    {
        if(GameController != null){
            if(!game_controller_script.PermitEvent){
                return;
            }
        }

        GameObject Player = GameObject.FindWithTag("Player");
        scene_manager_script.TargetMoveVectorObjectName = this.TargetVectorObjectName;
        if(Player != null)
        {
            Animator player_anim = Player.GetComponent<Animator>();
            GameObject GroundCheck = Player.transform.Find("GroundCheck").gameObject;
            GroundCheckScript ground_check_script = GroundCheck.GetComponent<GroundCheckScript>();
            ground_check_script.PermitParentMode = false;
            if(PlayerStop){
                Player.GetComponent<CharactorMovePermit>().StopGO();
                EventsSameSceneMove.Invoke();
            }
        }
        if(stage_control != null){

        }
        
        if(!FadeOut){
            SceneManager.LoadScene(SceneName);
            // StartCoroutine(LoadSceneAsync(SceneName));
        }else{
            TargetCanvasGroup.DOFade(endValue: 1, duration: FadeOutTime).SetEase(Ease.Linear).SetLink(this.gameObject).OnComplete(() => {
                // if(Time.timeScale == 0){
                //     Time.timeScale = 1;
                // }
                OpeningController opening_controller = this.gameObject.GetComponent<OpeningController>();
                if(opening_controller != null && !once){
                    opening_controller.FadeOutSound();
                    opening_controller.LightingCreateMode = false;
                    once = true;
                }
                StartCoroutine(WaitSceneMove(SceneMoveTimeAfterFadeOut));
                // TargetCanvasGroup.DOKill();
            });
        }
    }

    private IEnumerator LoadSceneAsync(string SceneName){
        AsyncOperation load = SceneManager.LoadSceneAsync(SceneName);
        while(!load.isDone){
            yield return null;
        }
    }

    public IEnumerator WaitSceneMove(float time){
        yield return new WaitForSeconds(time);
        // StartCoroutine(LoadSceneAsync(SceneName));
        SceneManager.LoadScene(SceneName);
    }

    private IEnumerator CountFlameWait(int frameCount, Action action){
        for(int i = 0; i < frameCount; i++){
            yield return null;
        }
        action.Invoke();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log(collision.gameObject.name);
        Debug.Log(collision.gameObject.tag);
        if(collision.gameObject.tag == "Player" && scene_move_mode == SceneMoveMode.Collision || scene_move_mode == SceneMoveMode.CollisionAndKey)
        {

            if(scene_move_mode == SceneMoveMode.CollisionAndKey)
            {
                collision_mode = true;
            }
            if (scene_move_mode == SceneMoveMode.Collision)
            {
                SceneMove();
            }
        }   
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            collision_mode = false;
        }   
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player" && scene_move_mode == SceneMoveMode.Collision || scene_move_mode == SceneMoveMode.CollisionAndKey)
        {
            if (scene_move_mode == SceneMoveMode.Collision)
            {
                SceneMove();
            }
        }   
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        if(scene_move_mode == SceneMoveMode.CollisionAndKey && other.gameObject.tag == "Player")
        {
            collision_mode = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            KeyCollisionOnce = false;
            collision_mode = false;
        }  
    }

    void SceneLoaded(Scene scene, LoadSceneMode mode)
    {
        GameObject Player = GameObject.FindWithTag("Player");
        if(Player != null)
        {
            GameObject GroundCheck = Player.transform.Find("GroundCheck").gameObject;
            GroundCheck.GetComponent<GroundCheckScript>().PermitParentMode = true;
        }
    }
}
