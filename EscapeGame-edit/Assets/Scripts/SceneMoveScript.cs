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

    public string SceneName;
    public Vector2 SceneMoveToPosition;

    public bool collision_mode = false;

    bool SceneMoveGo;

    public GameObject PlayerPrefab;

    public bool GameOverMode;

    public CanvasGroup TargetCanvasGroup;

    float fade_out_after_time;

    public float FadeOutTime;

    public float SceneMoveTimeAfterFadeOut;

    private bool once;
    private bool KeyCollisionOnce;

    public UnityEvent EventsSameSceneMove;

    GameControllerScript game_controller_script;
    GameObject GameController;
    private bool PlayerStop = true;

    StageControlScript stage_control;

    // Start is called before the first frame update
    void Start()
    {
        SceneManager.sceneLoaded += SceneLoaded;
        if (SceneManager.GetActiveScene().name == "GameOver")
        {
            GameOverMode = true;
        }
        if(scene_move_mode == SceneMoveMode.Start)
        {

            SceneMove();
        }
        collision_mode = false;
        GameController = GameObject.FindWithTag("GameController");
        if(GameController != null){
            game_controller_script = GameObject.FindWithTag("GameController").GetComponent<GameControllerScript>();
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
        if(SceneMoveGo){
            Debug.Log("SceneMoveGOがTrueになりましたーーーーーー");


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
        // if (GameOverMode)
        // {
        //     Instantiate(PlayerPrefab);
        // }

        if(GameController != null){
            stage_control = GameController.GetComponent<StageControlScript>();
        }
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
            stage_control.AlreadyPassedStage.Add(new Dictionary<string, bool>(){
                {
                    SceneManager.GetActiveScene().name, true
                },
                {
                    SceneName, true
                }
            });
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
            Debug.Log("Playerさんふれてるってー Scenemoveにーーー Stayyyy");
            collision_mode = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            Debug.Log("離れた―――――――――――――");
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
