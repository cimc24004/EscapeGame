using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Sirenix.OdinInspector;
public class Belongings : SerializedMonoBehaviour
{
    public Dictionary<ItemList, int> items_and_count_save = new Dictionary<ItemList, int>();
    GameControllerScript game_controller_script;
    ItemMenuScript item_menu_script;

    SelectStint select_stint;

    public bool ItemMenuUIExists = false;

    // Start is called before the first frame update
    void Start()
    {
        game_controller_script = GameObject.FindWithTag("GameController").GetComponent<GameControllerScript>();
        item_menu_script = game_controller_script.item_menu_script;
        select_stint = item_menu_script.gameObject.GetComponent<SelectStint>();
        if(this.gameObject.tag == "Player")
        {
            foreach (KeyValuePair<ItemList, int> item_and_count in items_and_count_save)
            {
                item_menu_script.ItemBelongingUIAdd(item_and_count.Key, item_and_count.Value);
            }
        }

    }

    // Update is called once per frame
    void Update()
    {
        if(this.gameObject.name == "PlayerPro"){
        }
    }

    public void ItemAdd(ItemList item_list, int item_get_count){
        Debug.Log("ItemAdd-----------" + this.gameObject.name);
        if(items_and_count_save.Count != 0){
            if(items_and_count_save.ContainsKey(item_list)){
                //すでに同じアイテムがあったら個数を追加する
                items_and_count_save[item_list] += item_get_count;
            }else{
                //同じアイテムがない(新しいアイテムをゲットするとき)
                items_and_count_save.Add(item_list, item_get_count);
            }
        }else{
            items_and_count_save.Add(item_list, item_get_count);
        }
        if(ItemMenuUIExists && this.gameObject.tag == "Player"){
            item_menu_script.ItemBelongingUIAdd(item_list, item_get_count);
        }
    }
    public void ItemAddFromInspector(ItemList item_list){
        Debug.Log("ItemAddFromInspector");
        ItemAdd(item_list, 1);
    }
    public void BelongingRemove(ItemList item_list){
        if(items_and_count_save.Count != 0){
            Debug.Log("BelongingRemoveが呼ばれたよおおお");
            items_and_count_save.Remove(item_list);
        }
    }
}
