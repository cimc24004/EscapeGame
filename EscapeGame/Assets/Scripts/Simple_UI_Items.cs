using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Sirenix.OdinInspector;
using DG.Tweening;
using UnityEngine.InputSystem;
public class Simple_UI_Items : SerializedMonoBehaviour
{
    public class Item
    {
        public GameObject TargetObject;
        public ItemList item_list;
        public int item_count;
        public Item(GameObject _itemObject, int count)
        {
            TargetObject = _itemObject;
            item_count = count;
        }
    }
    public List<Simple_UI_Item_Belonging> SimpleUIBelongings = new List<Simple_UI_Item_Belonging>();

    //public SortedDictionary<ItemList, Item> simple_items_set = new SortedDictionary<ItemList, Item>();
    public Dictionary<int, Item> simple_items_set = new Dictionary<int, Item>();
    private Belongings player_belongings;
    private ItemDatabaseController item_database_controller;
    private GameControllerScript game_controller_script;
    private ItemMenuScript item_menu_script;
    private PlayerInput player_input;
    private GameObject Player;
    // Start is called before the first frame update
    void Start()
    {
        item_database_controller = GameObject.FindWithTag("ItemController").GetComponent<ItemDatabaseController>();
        game_controller_script = GameObject.FindWithTag("GameController").GetComponent<GameControllerScript>();
        item_menu_script = game_controller_script.item_menu_script;
        player_input = game_controller_script.gameObject.GetComponent<PlayerInput>();
        Player = GameObject.FindWithTag("Player");
        player_belongings = Player.GetComponent<Belongings>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if (!item_menu_script.Open)
        {
            if (player_input.currentActionMap["SimpleItemUse_1"].triggered)
            {
                if(SimpleUIBelongings[0].SetItemList != null)
                {
                    this.Use(SimpleUIBelongings[0].SetItemList, 0);
                }
            }
            if (player_input.currentActionMap["SimpleItemUse_2"].triggered)
            {
                if (SimpleUIBelongings[1].SetItemList != null)
                {
                    this.Use(SimpleUIBelongings[1].SetItemList, 1);
                }

            }
            if (player_input.currentActionMap["SimpleItemUse_3"].triggered)
            {
                if (SimpleUIBelongings[2].SetItemList != null)
                {
                    this.Use(SimpleUIBelongings[2].SetItemList, 2);
                }
            }
        }

    }

    public void ItemSetToSimpleMenu(ItemList _item_list,int _itemCount, GameObject _TargetUIObject, int index)
    {

        simple_items_set[index].item_list = _item_list;
        Simple_UI_Item_Belonging simple_ui_item_belonging = _TargetUIObject.GetComponent<Simple_UI_Item_Belonging>();
        simple_ui_item_belonging.SetItemList = _item_list;
        simple_ui_item_belonging.SetItemCount = _itemCount;
        Image item_image_ui = simple_ui_item_belonging.SimpleBelongingUI.gameObject.GetComponent<Image>();
        item_image_ui.sprite = _item_list.ItemIcon;
        item_image_ui.gameObject.SetActive(true);
    }

    public void Use(ItemList item_list, int index)
    {
        GameObject Target = null;
        if(item_menu_script.PuttingMenuItemsAndBelongingGameObjects != null)
        {
            if (item_menu_script.PuttingMenuItemsAndBelongingGameObjects.ContainsKey(item_list))
            {
                Target = item_menu_script.PuttingMenuItemsAndBelongingGameObjects[item_list];
            }
        }
        Debug.Log("TargetItemMenuObject: " + Target);
        if(Target != null)
        {
            ItemBelongingScript item_belonging_script = Target.GetComponent<ItemBelongingScript>();

            item_belonging_script.ItemStatusSetToTarget(index);
        }


    }

}
