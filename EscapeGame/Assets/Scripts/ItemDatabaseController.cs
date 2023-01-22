using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using System.Linq;
using UnityEngine.InputSystem;
public class ItemDatabaseController : SerializedMonoBehaviour
{
    public Dictionary<ItemList,int> item_lists = new Dictionary<ItemList, int>();
    private void Start()
    {
    }
    private void Update()
    {



    }
    public void ItemAdd(ItemList item_list)
    {
        if (item_lists.ContainsKey(item_list))
        {
            item_lists[item_list] += 1;
        }
        else
        {
            item_lists.Add(item_list, 1);
        }
    }
    public void ItemUse(ItemList item_list)
    {
        if (item_lists.ContainsKey(item_list))
        {
            item_lists[item_list] -= 1;
        }
    }

}
