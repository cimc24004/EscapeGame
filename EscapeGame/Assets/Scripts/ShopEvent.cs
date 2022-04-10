using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Sirenix.OdinInspector;
using System;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class ShopSettings{
    [TableColumnWidth(10)]
    public UnityEvent ShopEvent;
    
}
public class ShopEvent : SerializedMonoBehaviour
{
    ItemDatabaseController item_database_controller;
    GameObject ItemController;

    public ShopSettings shop_settings;

    CharactorAutoMove charactor_auto_move;

    public List<ItemList> items_list_shop;

    public GameObject ItemDetailPrefab;

    public GameObject Items;


    public Canvas ShopCanvas;

    CharactorMovePermit charactor_move_permit;
    GameObject Player;


    public Scrollbar scroll_bar;

    ScrollingBySelectObject scroll_by_select;

    public UnityEvent CloseEvent;
    public UnityEvent OpenEvent;
    GameObject GameController;
    GameControllerScript game_controller_script;
    MoneyController money_controller;
    ScrollRect items_scrollrect;

    public KeyCode exit_key_code = KeyCode.Escape;

    PanelInItems panel_in_items;

    BuyCheckScript buy_check_script;
    // Start is called before the first frame update
    void Start()
    {
        ItemController = GameObject.FindWithTag("ItemController");
        item_database_controller = ItemController.GetComponent<ItemDatabaseController>();
        Player = GameObject.FindWithTag("Player");
        scroll_by_select = this.gameObject.GetComponent<ScrollingBySelectObject>();
        charactor_move_permit = Player.GetComponent<CharactorMovePermit>();
        charactor_auto_move = Player.GetComponent<CharactorAutoMove>();
        GameController = GameObject.FindWithTag("GameController");
        money_controller = GameController.GetComponent<MoneyController>();
        
        game_controller_script = GameController.GetComponent<GameControllerScript>();

        items_scrollrect = Items.GetComponent<ScrollRect>();

        panel_in_items = Items.GetComponent<PanelInItems>();

        buy_check_script = panel_in_items.ItemBuyUI.GetComponent<BuyCheckScript>();

        ItemListSetDetailUI();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(exit_key_code)){
            if(panel_in_items.ItemBuyUI.activeSelf){
                buy_check_script.Close();
            }else{
                ShopUIClose();
            }
        }

    }

    public void ShopGO(){
        if(!game_controller_script.PermitEvent){
            return;
        }
        game_controller_script.PermitEscMenuOpen = false;
        game_controller_script.PermitTabMenuOpen = false;
        // ItemListSetDetailUI();
        scroll_by_select.ChildItemSet();
        ShopCanvas.gameObject.SetActive(true);

        money_controller.MoneyUIShowOrHide(true);
        
        OpenEvent.Invoke();
        charactor_move_permit.Stop.Invoke();
        StartCoroutine(Coroutine.WaitByFlame(1, () => {
            Debug.Log(Items.transform.GetChild(0));
            Items.transform.GetChild(0).GetComponent<Selectable>().Select();
            
            items_scrollrect.verticalNormalizedPosition = 1;
        }));
    }

    public void ShopUIClose(){
        ShopCanvas.gameObject.SetActive(false);
        charactor_move_permit.Move.Invoke();

        money_controller.MoneyUIShowOrHide(false);


        CloseEvent.Invoke();
        // GameObject Target = EventSystem.current.currentSelectedGameObject;
        // Animator target_anim = Target.GetComponent<Animator>();
        // target_anim.SetTrigger("Normal");
        game_controller_script.PermitEscMenuOpen = true;
        game_controller_script.PermitTabMenuOpen = true;
        EventSystem.current.SetSelectedGameObject(null);
    }

    public void ItemListSetDetailUI(){
        foreach(ItemList item_list in items_list_shop){
            GameObject DetailUI = Instantiate(ItemDetailPrefab, this.transform.position, Quaternion.identity, Items.transform);
            ItemDetail item_detail_script = DetailUI.GetComponent<ItemDetail>();
            item_detail_script.items = Items;
            item_detail_script.MineItemList = item_list;
            item_detail_script.InitSetUI();
        }
    }
}
