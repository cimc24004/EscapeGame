using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Sirenix.OdinInspector;
using System.Linq;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
public class ChestOpenScript : SerializedMonoBehaviour
{
    public GameObject Player;
    private Belongings player_belongings;
    public UnityEvent OpenEvent;
    private bool col;
    private bool once = false;
    public bool OpenOnce = true;
    private ItemDatabaseController item_database_controlller;
    public Dictionary<string, int> item_key_and_count;
    public bool AlreadyOpended = false;
    public KeyCode OpenChestKey;
    public string OpenAnimName;
    private Animator anim;
    public Sprite OpendedImage;
    private AudioSource my_audio_source;
    private CharactorMovePermit player_move_permit;
    private Belongings chest_belongings;
    private ScenarioEvent scenario_event;
    private StageControlScript stage_control_script;
    private GameObject GameController;
    private PlayerInput player_input;
    private InputAction DecideUIAction;
    private string scene_name = "";
    // Start is called before the first frame update
    void Start()
    {
        anim = this.gameObject.GetComponent<Animator>();
        item_database_controlller = GameObject.FindWithTag("ItemController").GetComponent<ItemDatabaseController>();
        stage_control_script = GameObject.FindWithTag("GameController").GetComponent<StageControlScript>();
        my_audio_source = this.gameObject.GetComponent<AudioSource>();
        chest_belongings = this.gameObject.GetComponent<Belongings>();
        scenario_event = this.gameObject.GetComponent<ScenarioEvent>();
        GameController = GameObject.FindWithTag("GameController");
        player_input = GameController.GetComponent<PlayerInput>();
        DecideUIAction = player_input.currentActionMap["DecideUIAction"];
        foreach (KeyValuePair<string, int> item_key_count in item_key_and_count){
            Debug.Log(item_database_controlller.ItemSearchByQuery(item_key_count.Key));
            chest_belongings.ItemAdd(item_database_controlller.ItemSearchByQuery(item_key_count.Key), item_key_count.Value);
        }
        if(chest_belongings.items_and_count_save.First().Value == 0){
            scenario_event.ReplaceScenarioOne("#{ItemName}", chest_belongings.items_and_count_save.First().Key.ItemName, 0);
        }else if(chest_belongings.items_and_count_save.First().Value > 0){
            scenario_event.ReplaceScenarioOne("#{ItemName}", (chest_belongings.items_and_count_save.First().Key.ItemName) + "×" + chest_belongings.items_and_count_save.First().Value.ToString(), 0);
        }
        Player = GameObject.FindWithTag("Player");
        player_move_permit = Player.GetComponent<CharactorMovePermit>();
        player_belongings = Player.GetComponent<Belongings>();
        OpenEvent.AddListener(player_move_permit.StopGO);
        if(scenario_event.TableScenarioList[scenario_event.TableScenarioList.Count - 1].options_scenarios.HideScenarioUI){
            scenario_event.TableScenarioList[scenario_event.TableScenarioList.Count - 1].options_scenarios.events_end_after_key_push.AddListener(player_move_permit.MoveGO);
        }
        scene_name = SceneManager.GetActiveScene().name;
        //if(stage_control_script.AlreadyOpendedGameObjectNameWithStageName.ContainsKey(SceneManager.GetActiveScene().name)){
        //    if(stage_control_script.AlreadyOpendedGameObjectNameWithStageName[SceneManager.GetActiveScene().name].Contains(this.gameObject.name)){
        //        Opened();
        //    }
        //}
    }

    // Update is called once per frame
    void Update()
    {
        if(col && !once && !AlreadyOpended){
            if(DecideUIAction.triggered)
            {
                player_belongings.ItemAdd(chest_belongings.items_and_count_save.First().Key, chest_belongings.items_and_count_save.First().Value);
                OpenEvent.Invoke();
                my_audio_source.Play();
                AlreadyOpended = true;
                //stage_control_script.AlreadyOpendedGameObjectNameWithStageName[scene_name].Add(this.gameObject.name);
                // stage_control_script.AlreadyOpendedGameObjectNameWithStageName.Add(SceneManager.GetActiveScene().name, this.gameObject.name);
                anim.SetTrigger(OpenAnimName);
                once = true;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {

        if(other.gameObject.tag == "Player"){
            col = true;
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "Player"){
            col = false;
        }
    }
    public void Opened(){
        anim.enabled = false;
        this.gameObject.GetComponent<SpriteRenderer>().sprite = OpendedImage;
        scenario_event.CurrentLine = scenario_event.TableScenarioList.Count - 1;
        AlreadyOpended = true;
    }
}
