using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;

public class SimpleItemMenu : SerializedMonoBehaviour
{
    public class SimpleItemStatus
    {
        public ItemList item_list;
        public int item_count;
    }
    private ItemDatabaseController item_database_controller;
    public SimpleItemStatus simple_item_status;
    // Start is called before the first frame update
    void Start()
    {
        item_database_controller = GameObject.FindWithTag("ItemController").GetComponent<ItemDatabaseController>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ItemSetToSimpleMenu(ItemList item_list_key)
    {
        simple_item_status.item_count = item_database_controller.item_lists[item_list_key];
        simple_item_status.item_list = item_list_key;
    }
}
