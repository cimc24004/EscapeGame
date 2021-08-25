using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneMoveScript : MonoBehaviour
{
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

    public GameObject PlayerPrefab;

    public bool GameOverMode;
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
        SceneManager.LoadScene(SceneName);
    }

    void ResetPlayer()
    {

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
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
