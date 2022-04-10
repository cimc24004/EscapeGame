using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class BuyCheckScript : MonoBehaviour
{

    public int ItemBuyCount = 0;

    public ItemList ItemList;

    public Image BuyCheckImageUI;

    public Text ItemNameTextUI, ItemBuyCountTextUI;
    public Text ItemValueTextUI, BelongingNowCountUI;

    public Image ItemIconImageUI;
    public Image ModalImageUI;
    public Image CannotBuyUIImage;
    public Button OKButtonForCloseButtonUI;
    public int ItemBuyMaxCount = 99;

    public Button FirstSelectButton;

    public GameObject BeforeItemSelectCurrent;
    GameObject Player;

    Belongings player_belongings;
    MoneyController money_controller;
    SelectorManagerScript selector_manager;
    SoundBaseCreate sound_base_create;
    int BelongingItemNowCount = 0;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        player_belongings = Player.GetComponent<Belongings>();
        money_controller = GameObject.FindWithTag("GameController").GetComponent<MoneyController>();
        selector_manager = GameObject.FindWithTag("SelectorManager").GetComponent<SelectorManagerScript>();
        sound_base_create = this.gameObject.GetComponent<SoundBaseCreate>();
    }

    // Update is called once per frame
    void Update()
    {
        if(ItemBuyCount > ItemBuyMaxCount){
            ItemBuyCount = 99;
        }
        if(ItemBuyCount > 0){
            ItemBuyCountTextUI.text = ItemBuyCount.ToString();
        }else{
            //0以下だったら1を常に代入しておく。
            ItemBuyCount = 1;
        }

        if(ItemList != null){
            ItemIconImageUI.sprite = ItemList.ItemIcon;
            ItemNameTextUI.text = ItemList.ItemName;
        }

        ItemValueTextUI.text = "必要なマネー: " + (ItemBuyCount * ItemList.MoneyValue).ToString();
        if(player_belongings.items_and_count_save.ContainsKey(ItemList)){
            BelongingItemNowCount = player_belongings.items_and_count_save[ItemList];
        }else{
            BelongingItemNowCount = 0;
        }
        BelongingNowCountUI.text = "所持数: " + BelongingItemNowCount.ToString();

    }

    public void Enter(ItemList item_list){
        BeforeItemSelectCurrent = EventSystem.current.currentSelectedGameObject;
        
        FirstSelectButton.Select();
        ItemBuyCount = 1;
        this.ItemList = item_list;
    }

    public void ItemAddToTarget(){
        //アイテムを購入するときのイベント
        if(money_controller.MoneyDecrease(ItemList.MoneyValue)){
            player_belongings.ItemAdd(item_list: ItemList, item_get_count: ItemBuyCount);
            sound_base_create.Create();
            Close();
        }else{
            //購入できなかった時のイベント

            CannotBuyMessage();
            EventSystem.current.SetSelectedGameObject(OKButtonForCloseButtonUI.gameObject);
            selector_manager.SelectButtonFixed(OKButtonForCloseButtonUI.gameObject, true);

        }

    }

    public void Close(){
        BeforeItemSelectCurrent.GetComponent<Selectable>().Select();
        ItemBuyCount = 1;
        this.ItemList = null;
        ModalImageUI.gameObject.SetActive(false);
        CannotBuyUIImage.gameObject.SetActive(false);
        selector_manager.SelectButtonFixed(null, false);
        this.gameObject.SetActive(false);

    }
    public void CannotBuyMessage(){
        ModalImageUI.gameObject.SetActive(true);
        CannotBuyUIImage.gameObject.SetActive(true);
        
    }
    public void IncreaseBuyCount(){
        ItemBuyCount++;
    }

    public void DecreaseBuyCount(){
        ItemBuyCount--;
    }
}
