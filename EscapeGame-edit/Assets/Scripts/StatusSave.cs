using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Sirenix.OdinInspector;
public class StatusSave : SerializedMonoBehaviour
{
    public float HP;
    public float Attack;
    public float AttackUp;
    public float InitAttack;
    public Vector2 KnockPower;

    public Vector3 MyPosition;

    public GameObject DefaultObject;

    public float Defense;
    public float MaxHP;

    public float SpecialAttackIncreaseTime;
    public float SpecialAttackIncreaseTimeForIncreaseGeji;

    public float SpecialAttackDecreaseTime;
    public float SpecialAttackDecreaseTimeForDecreaseGeji;
    public bool AlreadyRest;
    public float SpecialAttackRange;
    public string SceneName;
    public Dictionary<ItemList, int> ItemsBelongingSave = new Dictionary<ItemList, int>();

    public List<ItemList> item_belongings_list;
    public List<int> item_count;

    public GameObject Player;

    PlayerStatus player_status;

    PlayerMoveScript player_move;

    PlayerSwordManControllerScript player_controller;

    Belongings player_belongings;

    GameControllerScript game_controller_script;
    private SceneManagerScript scene_manger_script;
    // Start is called before the first frame update
    void Start()
    {
        SceneManager.sceneUnloaded += OnSceneUnLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.activeSceneChanged += ActiveSceneChange;
        Player = GameObject.FindWithTag("Player");
        player_belongings = Player.GetComponent<Belongings>();
        player_status = Player.GetComponent<PlayerStatus>();
        game_controller_script = this.gameObject.GetComponent<GameControllerScript>();
        scene_manger_script = this.gameObject.GetComponent<SceneManagerScript>();
        if(SceneName == ""){
            SceneName = SceneManager.GetActiveScene().name;

        }
        // player_controller = Player.GetComponent<PlayerSwordManControllerScript>();
    }

    // Update is called once per frame
    void Update()
    {

        //MyPosition = Player.transform.position;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode){
        //ロード
        Player = GameObject.FindWithTag("Player");
        if(Player != null){
            if(AlreadyRest){
                player_status = Player.GetComponent<PlayerStatus>();
                player_belongings = Player.GetComponent<Belongings>();

                // Debug.Log("OnSceneLoaded Player is : " + Player);

                player_status.HP = this.HP;
                player_status.SpecialAttackRange = this.SpecialAttackRange;
                player_status.SpecialAttackDecreaseTime = this.SpecialAttackDecreaseTime;
                player_status.SpecialAttackDecreaseTimeForDecreaseGeji = this.SpecialAttackDecreaseTimeForDecreaseGeji;
                player_status.SpecialAttackIncreaseTime = this.SpecialAttackIncreaseTime;

                player_status.Attack = this.Attack;
                player_status.Attack = this.Attack;
                player_status.AttackUp = this.AttackUp;
                player_status.Defense = this.Defense;
                player_status.InitAttack = this.InitAttack;
                
                player_belongings.items_and_count_save = this.ItemsBelongingSave;
                if(scene_manger_script.SceneBeforeHistroyName == "GameOver"){
                    if(this.MyPosition != null){
                        if(SceneName == scene.name){
                            GameObject.FindWithTag("PositionDecideObject").transform.position = this.MyPosition;
                            Player.transform.position = this.MyPosition;
                        }
                    }

                }
            }
        }
        if(SceneManager.GetActiveScene().name == "GameOver"){
            game_controller_script.HPbars.SetActive(false);
            game_controller_script.SteminaBars.SetActive(false);
        }
    }
    public void Save(){
        this.HP = player_status.HP;
        this.Attack = player_status.Attack;
        this.AttackUp = player_status.AttackUp;
        this.Defense = player_status.Defense;
        this.InitAttack = player_status.InitAttack;
        this.SpecialAttackRange = player_status.SpecialAttackRange;
        this.SpecialAttackDecreaseTime = player_status.SpecialAttackDecreaseTime;
        this.SpecialAttackDecreaseTimeForDecreaseGeji = player_status.SpecialAttackDecreaseTimeForDecreaseGeji;
        this.SpecialAttackIncreaseTime = player_status.SpecialAttackIncreaseTime;
        this.SpecialAttackIncreaseTimeForIncreaseGeji = player_status.SpecialAttackIncreaseTimeForIncreaseGeji;
        this.MaxHP = player_status.MaxHP;
        this.ItemsBelongingSave = player_belongings.items_and_count_save;
        this.SceneName = SceneManager.GetActiveScene().name;
        this.MyPosition = Player.transform.position;
        this.AlreadyRest = true;
    }
    void ActiveSceneChange(Scene scene, Scene scene_2){
    //     Debug.Log("Scene_2: " + scene_2.name);
    //     Debug.Log("Scene: " + scene.name);
    //  if(scene_2.name != "GameOver"){
    //         Player = GameObject.FindWithTag("Player");
    //         Debug.Log("Is Player null? : " + Player);
    //         player_status = Player.GetComponent<PlayerStatus>();
    //         player_belongings = Player.GetComponent<Belongings>();

    //   }
    }

    void OnSceneUnLoaded(Scene scene){
        if(SceneManager.GetActiveScene().name == "GameOver"){
            //死んだら、HPをリセットする！
            this.HP = this.MaxHP;
            game_controller_script.HPbars.SetActive(true);
            game_controller_script.SteminaBars.SetActive(true);
        }
    }
}
