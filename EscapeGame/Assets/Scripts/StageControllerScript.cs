using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Sirenix.OdinInspector;
public enum RightOrLeftOrBoth{
    FromRight,
    FromLeft,
    Both
}
public class StageControllerScript : SerializedMonoBehaviour
{
    public bool MenuDisplayPermit = true;

    GameObject GameController;

    MenuDisplayScript menu_display;

    public Vector2 PlayerEndPosition;

    public Vector2 PlayerStartPosition;

    public List<GameObject> WannaDestroyGameObjects;
    public List<GameObject> AlreadyOpenedChests;
    public List<GameObject> Bosses;
    public bool AlreadyPassed;

    GameObject Player;
    
    Vector2 PlayerPositionGet;

    private bool RightNear;
    private bool LeftNear;

    private float PlayerToRightPositionDistance;
    private float PlayerToLeftPositionDistance;
    public List<string> stage_lists;

    [Header("ステージどこから入ってきたかRight or Left or Both and  Keyには実行する時間を指定 Valueにはその時間の時に実行する関数")]
    public Dictionary<float, Dictionary<RightOrLeftOrBoth, UnityEvent>> SceneLoadEventWithAlreadyPassed;
    // Start is called before the first frame update
    void Start()
    {
        MenuDisplayPermitSend(MenuDisplayPermit);
        Player = GameObject.FindWithTag("Player");
        PlayerPositionGet = Player.transform.position;
        PlayerToRightPositionDistance = Vector2.Distance(Player.transform.position, PlayerEndPosition);
        PlayerToLeftPositionDistance = Vector2.Distance(Player.transform.position, PlayerStartPosition);
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void BossDestroy()
    {
        foreach(GameObject boss in Bosses)
        {
            boss.SetActive(false);
        }
    }
    public IEnumerator InvokeTime(float time){
        yield return new WaitForSeconds(time);
        foreach(KeyValuePair<RightOrLeftOrBoth, UnityEvent> key_value_pair in SceneLoadEventWithAlreadyPassed[time]){
            Debug.Log(key_value_pair.Key);
            Debug.Log(PlayerToRightPositionDistance);
            Debug.Log(PlayerToLeftPositionDistance);
            //StageEndOrStageStart側にいるかどうか判定
            if(key_value_pair.Key == RightOrLeftOrBoth.FromLeft && PlayerToRightPositionDistance > PlayerToLeftPositionDistance){
                //左から来た場合
                Debug.Log("左から来た―――――――――――――");
                
                key_value_pair.Value.Invoke();

            }else if(key_value_pair.Key == RightOrLeftOrBoth.FromRight && PlayerToRightPositionDistance < PlayerToLeftPositionDistance){
                Debug.Log("右から来た――――――――――");
                //右から来た場合

                key_value_pair.Value.Invoke();
            }else if(key_value_pair.Key == RightOrLeftOrBoth.Both){
                //両方　どっちでもじっこうする。
                Debug.Log("両方どっちからでもきたーーーーーーーーー??");
                key_value_pair.Value.Invoke();
            
            }
        }
        // SceneLoadEventWithAlreadyPassed[time].Invoke();
    }

    public void DestroyGameObjects(){
        foreach(GameObject wanna_destroy in WannaDestroyGameObjects){
            if(wanna_destroy != null){
                wanna_destroy.SetActive(false);
            }
        }
    }

    public void AlreadyOpenedChestsCheck(){
        foreach(GameObject AlreadyOpenedChest in AlreadyOpenedChests){
            ChestOpenScript already_chest_script = AlreadyOpenedChest.GetComponent<ChestOpenScript>();
            already_chest_script.Opened();
        }
    }

    public void MenuDisplayPermitSend(bool permit){
        if(GameController == null){
            GameController = GameObject.FindWithTag("GameController");
            menu_display = GameController.GetComponent<MenuDisplayScript>();
        }

        if(GameController != null){
            menu_display.DisplayPermit = permit;
        }
    }
}
