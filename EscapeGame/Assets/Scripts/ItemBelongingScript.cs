using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class ItemBelongingScript : MonoBehaviour
{
    public ItemMenuScript item_menu_script;
    public ItemList my_item_list;

    public int ItemBelongingsCount;
    public Image ItemIconUI;

    public Text ItemCountTextUI;
    public Text ItemNameTextUI;
    public AudioClip CannotUseClip;
    public AudioClip CanUsedClip;

    GameObject Player;

    PlayerStatus player_status;

    Belongings player_belongings;
    private AudioSource ItemSource;

    public int Myindex;
    private PlayerInput player_input;
    private string KeyPushedName = "";
    GameControllerScript game_controller_script;
    private Simple_Item_script simple_item_script;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        player_status = Player.GetComponent<PlayerStatus>();
        player_belongings = Player.GetComponent<Belongings>();
        ItemSource = this.gameObject.GetComponent<AudioSource>();
        game_controller_script = GameObject.FindWithTag("GameController").GetComponent<GameControllerScript>();
        player_input = game_controller_script.gameObject.GetComponent<PlayerInput>();
    }

    // Update is called once per frame
    void Update()
    {
        if(ItemBelongingsCount <= 0 && item_menu_script.PuttingMenuItemsAndBelongingGameObjects != null){
            if(item_menu_script.PuttingMenuItemsAndBelongingGameObjects.Count != 0){
                item_menu_script.PuttingMenuItemsAndBelongingGameObjects.Remove(my_item_list);
                player_belongings.BelongingRemove(my_item_list);
                Destroy(this.gameObject);
            }
        }
        if(player_belongings.items_and_count_save.Count != 0 && player_belongings.items_and_count_save != null && item_menu_script.PuttingMenuItemsAndBelongingGameObjects != null){
            if(player_belongings.items_and_count_save.ContainsKey(my_item_list)){
                ItemBelongingsCount = player_belongings.items_and_count_save[my_item_list];
            }
        }
        if (ItemBelongingsCount != 0){
            if(ItemBelongingsCount > 1){
                ItemCountTextUI.text = ItemBelongingsCount.ToString();
            }else if(ItemBelongingsCount == 1){
                //もし1だったら表示しない
                ItemCountTextUI.text = "";
            }
        }else{
            
        }
        if (player_input.currentActionMap["SimpleItemUse_1"].WasPressedThisFrame())
        {
            KeyPushedName = "SimpleItemUse_1";
            Debug.Log("Opended: " + item_menu_script.Open);
            if (!item_menu_script.Open && simple_item_script != null) {
                simple_item_script.ItemUseFromSimpleItemMenu(0);
            }
        }
        else if(player_input.currentActionMap["SimpleItemUse_1"].WasReleasedThisFrame())
        {
            KeyPushedName = "";
        }
        if (player_input.currentActionMap["SimpleItemUse_2"].WasPressedThisFrame())
        {
            KeyPushedName = "SimpleItemUse_2";
            if (!item_menu_script.Open)
            {
                simple_item_script.ItemUseFromSimpleItemMenu(1);
            }
        }
        else if (player_input.currentActionMap["SimpleItemUse_2"].WasReleasedThisFrame())
        {
            KeyPushedName = "";
        }
        if (player_input.currentActionMap["SimpleItemUse_3"].WasPressedThisFrame())
        {
            KeyPushedName = "SimpleItemUse_3";
            if (!item_menu_script.Open)
            {
                simple_item_script.ItemUseFromSimpleItemMenu(2);
            }
        }
        else if (player_input.currentActionMap["SimpleItemUse_3"].WasReleasedThisFrame())
        {
            KeyPushedName = "";
        }
    }
    public void ItemMenuSetOnClick()
    {

    }
    public void ItemStatusSetToTarget(){
        //アイテムをクリックしたときにステータスセット
        Debug.Log("ItemStautsSetToTarget");
        if (KeyPushedName != "")
        {
            if (item_menu_script.Open)
            {
                if (simple_item_script == null)
                {
                    simple_item_script = game_controller_script.simple_item_script;
                }
                int number = int.Parse(KeyPushedName.Replace("SimpleItemUse_", "")) - 1;
                //GameObject TargetObject = simple_item_script.SimpleMenuUIObjects[number];
                simple_item_script.ItemSet(number, my_item_list);
                return;
            }
        }
        bool result = player_status.StatusSet(new Dictionary<string, float>(){
            {
                "Defense",
                my_item_list.DefensePower
            },
            {
                "Attack",
                my_item_list.AttackPower
            },
            {
                "HP",
                player_status.HP + my_item_list.LifeUp
            },
        });
        if(result){
            Debug.Log("Result成功しました？ アイテム使用に");
            //成功したかどうか 成功したらサブメニューからも数を減らしておく。
            if(player_belongings.items_and_count_save.ContainsKey(my_item_list)){
                player_belongings.items_and_count_save[my_item_list] += -1;
            }

            ItemSource.clip = CanUsedClip;
        }else{
            ItemSource.clip = CannotUseClip;
        }
        ItemSource.Play();
    }

    private void OnDestroy()
    {
        //OnDestroyは削除されてから実行されるんじゃなくて削除される前に実行されるから、　削除したはずのオブジェクトがまだ残っている判定になってる。
        GameObject TargetSelectObject = null;
        Selectable target_selectable = null;
        Button target_button = null;
        if(item_menu_script.items_transform.childCount != 0 && (this.transform.GetSiblingIndex() - 1) > -1){
             TargetSelectObject = item_menu_script.items_transform.GetChild(this.transform.GetSiblingIndex() - 1).gameObject;
             target_selectable = TargetSelectObject.GetComponent<Selectable>();
             target_button = TargetSelectObject.GetComponent<Button>();
            if(TargetSelectObject != null){
                //自分より後ろのボタンがあったら
                if(target_selectable != null){
                    target_selectable.Select();
                }else if(target_button != null){
                    target_button.Select();
                }
            }else{

            }
        }else if((item_menu_script.items_transform.childCount - 1) != 0 && (this.transform.GetSiblingIndex() - 1) == -1){
            //自分より後ろのボタンがなかったら
            TargetSelectObject = item_menu_script.items_transform.GetChild(1).gameObject;
            Debug.Log("TargetSelectObjectは0こめのはず――" + TargetSelectObject);
            if(TargetSelectObject != null){

                target_selectable = TargetSelectObject.GetComponent<Selectable>();

                target_button = TargetSelectObject.GetComponent<Button>();
                Debug.Log("TargetSelectable: " + target_selectable);
                Debug.Log("TargetButton: " + target_button);
                if(target_selectable != null){
                    target_selectable.Select();
                }else if(target_button != null){
                    target_button.Select();
                }
            }
        }
    }
}
