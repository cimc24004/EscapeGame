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
    public List<GameObject> Enemies;
    public bool AlreadyPassed;

    GameObject Player;
    
    Vector2 PlayerPositionGet;

    public List<string> stage_lists;

    [Header("ステージどこから入ってきたかRight or Left or Both and  Keyには実行する時間を指定 Valueにはその時間の時に実行する関数")]
    public Dictionary<float, Dictionary<RightOrLeftOrBoth, UnityEvent>> SceneLoadEventWithAlreadyPassed;
    // Start is called before the first frame update
    void Start()
    {
        MenuDisplayPermitSend(MenuDisplayPermit);
        Player = GameObject.FindWithTag("Player");
        PlayerPositionGet = Player.transform.position;
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void EnemyDestroy()
    {
        foreach (GameObject enemy in Enemies)
        {
            enemy.SetActive(false);
        }
    }
    public void BossDestroy()
    {
        foreach(GameObject boss in Bosses)
        {
            boss.SetActive(false);
        }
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
