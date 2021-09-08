using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine.Events;
using UnityEngine.EventSystems;
public class SceneMoveScript : SerializedMonoBehaviour
{
    public bool FadeOut;

    public UnityEvent action;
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

    bool collision_mode;

    bool SceneMoveGo;

    public GameObject PlayerPrefab;

    public bool GameOverMode;

    public CanvasGroup TargetCanvasGroup;

    float fade_out_after_time;

    public float FadeOutTime;

    public float SceneMoveTimeAfterFadeOut;

    bool once;
    // Start is called before the first frame update
    void Start()
    {
        SceneManager.sceneLoaded += SceneLoaded;
        if (SceneManager.GetActiveScene().name == "GameOver")
        {
            Destroy(GameObject.FindWithTag("DontDestroyOnLoad"));
            GameOverMode = true;
        }
        if(scene_move_mode == SceneMoveMode.Start)
        {

            SceneMove();
        }

    }


    // Update is called once per frame
    void Update()
    {
        if(collision_mode && scene_move_mode == SceneMoveMode.CollisionAndKey)
        {
            if (Input.GetKeyDown(MoveKey))
            {

                SceneMove();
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
        if (GameOverMode)
        {
            //Instantiate(PlayerPrefab);
        }
        GameObject Player = GameObject.FindWithTag("Player");
        if(Player != null)
        {
            GameObject GroundCheck = Player.transform.Find("GroundCheck").gameObject;
            GroundCheckScript ground_check_script = GroundCheck.GetComponent<GroundCheckScript>();
            ground_check_script.PermitParentMode = false;
        }
        if(!FadeOut){
            SceneManager.LoadScene(SceneName);
        }else{
            TargetCanvasGroup.DOFade(endValue: 1, duration: FadeOutTime).SetEase(Ease.Linear).OnComplete(() => {
            Debug.Log("OnComplete!!!!!!!!!!!!!!!!!!!!!!1");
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

    public void FadeOutEvent(){
    } 

    void ResetPlayer()
    {

    }

    public IEnumerator WaitSceneMove(float time){
        yield return new WaitForSeconds(time);
        SceneManager.LoadScene(SceneName);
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
                Debug.Log("SceneMove");
                SceneMove();
            }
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
