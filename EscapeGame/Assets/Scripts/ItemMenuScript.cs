using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Sirenix.OdinInspector;
using UnityEngine.EventSystems;
public class ItemMenuScript : SerializedMonoBehaviour
{
    GameObject GameController;

    Belongings player_belongings;
    
    GameObject Player;

    CharactorMovePermit player_move_permit;

    public GameObject BelongingItemUI;

    public Transform items_transform;

    public Dictionary<ItemList, GameObject> PuttingMenuItemsAndBelongingGameObjects = new Dictionary<ItemList, GameObject>();

    public Vector2 PositionDisplay;
    public Vector2 PositionHide;

    RectTransform my_rect_trans;

    GameControllerScript game_controller_script;
    public bool Open;
    public AudioClip OpenClip;
    public AudioClip CloseClip;
    private AudioSource audio_source;
    SelectStint select_stint;

    void Start()
    {
        GameController = GameObject.FindWithTag("GameController");
        my_rect_trans = this.gameObject.GetComponent<RectTransform>();
        game_controller_script = GameController.GetComponent<GameControllerScript>();
        select_stint = game_controller_script.item_menu_script.gameObject.GetComponent<SelectStint>();
        audio_source = this.gameObject.GetComponent<AudioSource>();
    }

    void Update()
    {
        
    }

    public void MenuOpen(){
        // When Open
        Debug.Log("Open-----------------:" + Open);
        if(Player == null){
            Player = GameObject.FindWithTag("Player");
        }
        if(!Open){
            //開く
            audio_source.clip = OpenClip;
            audio_source.Play();

            game_controller_script.PermitEvent = false;
            EventSystem.current.SetSelectedGameObject(null);
            player_belongings = Player.GetComponent<Belongings>();
            player_move_permit = Player.GetComponent<CharactorMovePermit>();
            if(items_transform.childCount != 0){
                GameObject TargetSelect = items_transform.GetChild(0).gameObject;
                if(TargetSelect != null){
                    TargetSelect.GetComponent<Button>().Select();
                }
            }
            // this.gameObject.SetActive(true);
            my_rect_trans.localPosition = PositionDisplay;
            player_move_permit.Stop.Invoke();
            Open = true;
        }else{
            //閉じるとき
            audio_source.clip = CloseClip;
            audio_source.Play();
            
            EventSystem.current.SetSelectedGameObject(null);
            player_move_permit.Move.Invoke();
            my_rect_trans.localPosition = PositionHide;
            game_controller_script.PermitEvent = true;
            // this.gameObject.SetActive(false);
            Open = false;
        }

    }
    public void ItemBelongingUIAdd(ItemList item_list, int ItemCount = 1){
        Debug.Log("ItemBelongingUIADD_Name: " + item_list.ItemName);
        if(PuttingMenuItemsAndBelongingGameObjects.ContainsKey(item_list)){
            ItemBelongingScript already_exists_item_belonging = PuttingMenuItemsAndBelongingGameObjects[item_list].gameObject.GetComponent<ItemBelongingScript>();
            ItemBelongingUISet(item_list, already_exists_item_belonging, ItemCount);

        }else{
            GameObject BelongingItemObject = Instantiate(BelongingItemUI, this.transform.position, Quaternion.identity, items_transform);
            ItemBelongingScript item_belonging_script = BelongingItemObject.GetComponent<ItemBelongingScript>();
            item_belonging_script.Myindex = items_transform.childCount;
            item_belonging_script.my_item_list = item_list;
            ItemBelongingUISet(item_list, item_belonging_script, ItemCount);
        
            PuttingMenuItemsAndBelongingGameObjects.Add(item_list, BelongingItemObject);
            
        }
    }

    private void ItemBelongingUISet(ItemList item_list, ItemBelongingScript item_belonging_script, int ItemCount){
        item_belonging_script.my_item_list = item_list;
        item_belonging_script.ItemBelongingsCount = ItemCount;
        item_belonging_script.item_menu_script = this;
        item_belonging_script.ItemNameTextUI.text = item_list.ItemName;
        item_belonging_script.ItemIconUI.sprite = item_list.ItemIcon;
    }
}
