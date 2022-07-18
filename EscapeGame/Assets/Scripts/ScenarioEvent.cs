using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using System;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
[Serializable]
public class TableScenarioLists{
    public enum Order{
        Start,
        End        
    }
    [TableColumnWidth(10)]
    public string CharaName;
    [TableColumnWidth(40)]
    [TextArea]
    public string Scenario;


    [TableColumnWidth(10)]
    public OptionsScenario options_scenarios;

    public TableScenarioLists(string _CharaName, string _Scenario, OptionsScenario _options_scenario){
        this.CharaName = _CharaName;
        this.Scenario = _Scenario;
        this.options_scenarios = _options_scenario;
    }
    [Header("シナリオは選択肢なのかどうか")]
    [HideInInspector]
    public bool ChooseScenarioMode;
}
[Serializable]
public class OptionsScenario{
    public float ScenarioSpeed = 0.03f;

    public UnityEvent events_start;
    public UnityEvent events_end;
    public UnityEvent events_end_after_key_push;

    public bool ChooseMode = false;
    public bool OnceEvent = false;
    public bool OnceHideScenarioUI;
    [ShowIf("ChooseMode")]
    public int ChooseKey;

    public bool HideScenarioUI;
    public bool HideCharaNameUI;
    public OptionsScenario(float ScenarioSpeed, UnityEvent events_start, UnityEvent events_end, UnityEvent events_end_after_key_push, bool ChooseMode, int ChooseKey, bool HideScenarioUIMode, bool HideCharaNameUIMode){
        this.ScenarioSpeed = ScenarioSpeed;
        this.events_start = events_start;
        this.events_end = events_end;
        this.events_end_after_key_push = events_end_after_key_push;
        this.ChooseMode = ChooseMode;
        this.ChooseKey = ChooseKey;
        this.HideScenarioUI = HideScenarioUIMode;
        this.HideCharaNameUI = HideCharaNameUIMode;
    }
}

public class ScenarioEvent : SerializedMonoBehaviour
{

    [Header("自動的に流すシナリオリスト")]
    [TableList]
    public List<TableScenarioLists> TableScenarioList = new List<TableScenarioLists>();

    public bool OnceThrough = false;
    private GameObject ScenarioController;
    private bool ScenarioEnd = false;
    private ScenarioController scenario_controller;
    private StageControlScript stage_control_script;
    private CharactorMovePermit player_move_permit;
    public Image ScenarioImage;
    public Text ScenarioText;
    public Text CharaText;
    public GameObject ChooseCanvas;
    public GameObject ScenarioCanvas;
    public Button YesButtonUI;
    public Button NoButtonUI;
    public int CurrentLine;

    public int NextLine;
    public bool ScenarioGOMode;

    public KeyCode ScenarioGOKey = KeyCode.Space;

    public bool AlreadyScenario;
    private GameObject GameController;
    private MenuDisplayScript menu_display_script;
    private GameControllerScript game_controller_script;
    private PlayerInput player_input;
    private ChooseScenarioEvent choose_scenario_event;
    private int LengthScenario;

    private float time_now_scenario;

    private bool ScenarioPermit = true;

    private bool ScenarioPlaying = false;
    private bool once_1;
    private bool keyPushScenarioGOOnce = false;
    private int BeforeCurrentLine;
    private bool OnceEventToOnce;
    private bool ScenarioAllEnd;
    public AudioClip audio_clip;
    public AudioSource audioSource;
    private string scene_name;
    private InputAction DecideUIAction;
    private InputAction AttackAction;
    // Start is called before the first frame update
    void Start()
    {
        ScenarioController = GameObject.FindWithTag("ScenarioController");
        scenario_controller = ScenarioController.GetComponent<ScenarioController>();
        GameController = GameObject.FindWithTag("GameController");
        menu_display_script = GameController.GetComponent<MenuDisplayScript>();
        game_controller_script = GameController.GetComponent<GameControllerScript>();
        if(audioSource == null)
        {
            audioSource = this.gameObject.GetComponent<AudioSource>();
        }
        if (audio_clip != null){
            audioSource.clip = audio_clip;
        }
        choose_scenario_event = this.gameObject.GetComponent<ChooseScenarioEvent>();
        stage_control_script = GameController.GetComponent<StageControlScript>();
        scene_name = SceneManager.GetActiveScene().name;
        player_input = GameController.GetComponent<PlayerInput>();
        if (ScenarioImage == null){
            ScenarioImage = scenario_controller.ScenarioImage;
        }
        if(ScenarioText == null){
            ScenarioText = scenario_controller.ScenarioText;
        }
        if(ScenarioCanvas == null){
            ScenarioCanvas = scenario_controller.ScenarioCanvas.gameObject;
        }
        if(CharaText == null){
            CharaText = scenario_controller.CharaText;
        }
        if(YesButtonUI == null){
            YesButtonUI = scenario_controller.YesButtonUI;
        }
        if(NoButtonUI == null){
            NoButtonUI = scenario_controller.NoButtonUI;
        }
        if(ChooseCanvas == null){
            ChooseCanvas = scenario_controller.ChooseBox.gameObject;
        }
        if (stage_control_script.AlreadySpokeWithStageName.ContainsKey(scene_name))
        {
            if (stage_control_script.AlreadySpokeWithStageName[scene_name].Contains(this.gameObject.name))
            {
                OnceThrough = true;
            }
        }

        DecideUIAction = player_input.currentActionMap["DecideUIAction"];
        AttackAction = player_input.currentActionMap["Attack"];
    }

    void Update()
    {
        if(this.gameObject.name == "VagrantNPC")
        {
        }
        if (CurrentLine > TableScenarioList.Count - 1 ){
            OnceThrough = true;
            ScenarioPermit = false;
        }else{
        }
        if(ScenarioPermit){
            if(ScenarioGOMode){
                if(!AlreadyScenario){
                    if(TableScenarioList[CurrentLine].options_scenarios.HideCharaNameUI){
                        CharaText.transform.parent.gameObject.SetActive(false);
                    }else{
                        CharaText.transform.parent.gameObject.SetActive(true);
                    }
                    time_now_scenario += Time.deltaTime;


                    if(TableScenarioList[CurrentLine].options_scenarios.events_start != null){
                        TableScenarioList[CurrentLine].options_scenarios.events_start.Invoke();
                    }

                    if(TableScenarioList[CurrentLine].options_scenarios.OnceEvent && OnceThrough && TableScenarioList[CurrentLine].options_scenarios.OnceHideScenarioUI){
                        if(!OnceEventToOnce){
                            HideScenario();
                            TableScenarioList[CurrentLine].options_scenarios.events_end_after_key_push.Invoke();
                            OnceEventToOnce = true;
                            return;
                        }

                    }
                    if(TableScenarioList[CurrentLine].options_scenarios.OnceEvent && !TableScenarioList[CurrentLine].options_scenarios.OnceHideScenarioUI){
                        if(CurrentLine >= TableScenarioList.Count)
                        {
                            ScenarioReset();
                            return;
                        }
                        SetNextLine();
                    }
                    if(!String.IsNullOrEmpty(TableScenarioList[CurrentLine].Scenario)){
                        if(LengthScenario == TableScenarioList[CurrentLine].Scenario.Length){
                            AlreadyScenario = true;
                        }
                    }
                }else{
                    if(TableScenarioList[CurrentLine].options_scenarios.events_end != null){
                        TableScenarioList[CurrentLine].options_scenarios.events_end.Invoke();
                        time_now_scenario = 0;
                    }
                }
            }
            if(ScenarioPlaying){
                //シナリオの文字を流しているときにキーを押したら
                CharaText.text = TableScenarioList[CurrentLine].CharaName;
                //飛ばせるようにする。
                if(!AlreadyScenario){
                    if(DecideUIAction.triggered )
                    {
                        LengthScenario = TableScenarioList[CurrentLine].Scenario.Length;
                        ScenarioText.text = TableScenarioList[CurrentLine].Scenario;
                        AlreadyScenario = true;
                    }
                }else{
                    //シナリオの文字がすでに表示完了だった場合でキーを押したら
                    //つぎのLineに飛ぶ。
                    if(DecideUIAction.triggered )
                    {
                        if(TableScenarioList[CurrentLine].options_scenarios.events_end_after_key_push != null){
                            TableScenarioList[CurrentLine].options_scenarios.events_end_after_key_push.Invoke();
                        }
                        if(TableScenarioList[CurrentLine].options_scenarios.HideCharaNameUI){
                            //CharaNameを表示するUIを無効にしたいという設定だったら
                            CharaText.transform.parent.gameObject.SetActive(false);
                        }else{
                            CharaText.transform.parent.gameObject.SetActive(true);
                        }

                        if(TableScenarioList[CurrentLine].options_scenarios.HideScenarioUI){
                            if (stage_control_script.AlreadySpokeWithStageName.ContainsKey(scene_name))
                            {
                                if (!stage_control_script.AlreadySpokeWithStageName[scene_name].Contains(this.gameObject.name))
                                {
                                    stage_control_script.AlreadySpokeWithStageName[scene_name].Add(this.gameObject.name);
                                }
                            }
                            HideScenario();
                        }else if(!TableScenarioList[CurrentLine].options_scenarios.HideScenarioUI){
                            ScenarioCanvas.SetActive(true);
                        }

                        if(TableScenarioList[CurrentLine].options_scenarios.ChooseMode){
                            //選択肢モードがTrueならば。
                            YesButtonUI.onClick.RemoveAllListeners();
                            NoButtonUI.onClick.RemoveAllListeners();
                            ChooseCanvas.SetActive(true);
                            ChooseEventAdd(TableScenarioList[CurrentLine].options_scenarios.ChooseKey);

                        }

                        if(!TableScenarioList[CurrentLine].options_scenarios.ChooseMode){
                            //洗濯しモードがFalseならば次のラインに進む。 Trueの場合はこっちでは進まず、選択ボタンを押したら進むようにする。
                            SetNextLine();
                        }
                    }
                }
            }
        }

        

        if(CurrentLine > TableScenarioList.Count - 1 ){
            ScenarioPermit = false;
        }else{

        }

    }
    // Update is called once per frame
    void FixedUpdate()
    {
        if (CurrentLine > TableScenarioList.Count - 1)
        {
            ScenarioPermit = false;
        }
        else
        {

        }
        if (ScenarioPermit && ScenarioGOMode && !AlreadyScenario){
            if(TableScenarioList[CurrentLine] != null){
                if(!String.IsNullOrEmpty(TableScenarioList[CurrentLine].Scenario) && !ScenarioEnd){
                    if(TableScenarioList[CurrentLine].options_scenarios.ScenarioSpeed < time_now_scenario){
                        //一文字の表示が終わったら

                        ScenarioPlaying = true;
                        // Debug.Log("TableScenarioList: " + TableScenarioList[CurrentLine]);
                        // Debug.Log("ScenarioText: " + TableScenarioList[CurrentLine].Scenario);
                        ScenarioText.text = TableScenarioList[CurrentLine].Scenario.Substring(0, LengthScenario + 1);
                        if(audioSource.clip != null){
                            audioSource.PlayOneShot(audioSource.clip);
                        }
                        LengthScenario++;
                        time_now_scenario = 0;
                    }
                }
            }
        }

    }

    public void ReplaceScenarioText(){
        
    }
    public void ReplaceScenarioOne(string target, string change, int index = -1){
        if(index >= 0){
            if(TableScenarioList[CurrentLine].Scenario.Contains(target)){
                TableScenarioList[CurrentLine].Scenario = TableScenarioList[CurrentLine].Scenario.Replace(target,change);
            }
        }else{
            if(TableScenarioList[index].Scenario.Contains(target)){
                TableScenarioList[index].Scenario = TableScenarioList[index].Scenario.Replace(target,change);
            }
        }

        
    }
    public void ScenarioStart(){
        if(game_controller_script == null){
            game_controller_script = GameObject.FindWithTag("GameController").GetComponent<GameControllerScript>();
        }
        if(!game_controller_script.PermitEvent){
            return;
        }
        game_controller_script.PermitEscMenuOpen = false;
        game_controller_script.PermitTabMenuOpen = false;

        Debug.Log("ScenarioStart---------void------------Table");
        if(ScenarioCanvas != null){
            ScenarioCanvas.SetActive(true);
        }
        ScenarioReset();
        
    }

    public void ScenarioReset(int _CurrentLine = 0){
        CurrentLine = _CurrentLine;
        LengthScenario = 0;
        time_now_scenario = 0;
        AlreadyScenario = false;
        ScenarioGOMode = true;
        ScenarioPermit = true;
        ScenarioEnd = false;
        ScenarioPlaying = false;
        OnceEventToOnce = false;
        ScenarioAllEnd = false;
        game_controller_script.PermitTabMenuOpen = true;
        CharaText.transform.parent.gameObject.SetActive(true);
        CharaText.text = "";

        ScenarioText.text = "";
        
        foreach(TableScenarioLists table_list in TableScenarioList.ToArray()){
            if(table_list.ChooseScenarioMode == true){
                TableScenarioList.Remove(table_list);
            }
        }
        foreach(TableScenarioLists table_list in TableScenarioList.ToArray()){
            Debug.Log("削除したあとのlistたちーー：" + table_list);
        }
        Debug.Log("ScenarioTableResetTable");
        keyPushScenarioGOOnce = false;
    }

    private void ChooseEventAdd(int _ChooseKey){

        YesButtonUI.onClick.AddListener(() => {{
            choose_scenario_event.ScenarioSetToScenarioEvent(ChooseScenarioEvent.YesOrNo.Yes, _ChooseKey);
            SetNextLine();
            ChooseCanvas.SetActive(false);
            Debug.Log("SetNeCLICKxtLine-----YES-----: ");
        }});
        NoButtonUI.onClick.AddListener(() => {{
            choose_scenario_event.ScenarioSetToScenarioEvent(ChooseScenarioEvent.YesOrNo.No, _ChooseKey);
            SetNextLine();
            ChooseCanvas.SetActive(false);
            Debug.Log("SetNextLine-CLICK----NO-------------: ");
            // NoButtonUI.onClick.RemoveAllListeners();
        }});
    }
    private void HideScenario(){
        ScenarioText.text = "";
        CharaText.text = "";
        ScenarioCanvas.SetActive(false);
        ScenarioEnd = true;
        ScenarioAllEnd = true;
        ScenarioPermit = false;
        game_controller_script.PermitTabMenuOpen = true;
    }
    public void ScenarioCurrentLineReset(){
        ScenarioReset(BeforeCurrentLine);

    }

    public void SetNextLine(){

        time_now_scenario = 0;
        LengthScenario = 0;
        AlreadyScenario = false;
        once_1 = false;
        keyPushScenarioGOOnce = false;
        BeforeCurrentLine = CurrentLine;
        CurrentLine++;

    }
    public void ScenarioSet(TableScenarioLists table_lists, bool _choose){
        Debug.Log("ScenarioSet---GetTableLists: " + table_lists);
        if(table_lists != null){
            table_lists.ChooseScenarioMode = _choose;
            TableScenarioList.Add(table_lists);
        }


    }
    private void ReturnScenarioEvent(){
        
    }
}

