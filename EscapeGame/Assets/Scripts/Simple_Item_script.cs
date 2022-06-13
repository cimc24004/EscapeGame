using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using UnityEngine.UI;

public class Simple_Item_script : SerializedMonoBehaviour
{
    public List<GameObject> SimpleMenuUIObjects;
    public Dictionary<GameObject, ItemList> SimpleItemWithObjects = new Dictionary<GameObject, ItemList>();
    private Belongings player_belongings;
    private GameObject Player;
    private ItemMenuScript item_menu_script;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        player_belongings = Player.GetComponent<Belongings>();
        item_menu_script = GameObject.FindWithTag("GameController").GetComponent<GameControllerScript>().item_menu_script;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ItemSet(int _index, ItemList item_list)
    {
        //ItemList target_item = SimpleItemWithObjects[SimpleMenuUIObjects[_index]];
        int having_count = player_belongings.items_and_count_save[item_list];
        
        GameObject TargetSetObject = SimpleMenuUIObjects[_index];
        SimpleItemWithObjects[TargetSetObject] = item_list;
        Image TargetImage = TargetSetObject.GetComponent<Image>();
        TargetImage.sprite = item_list.ItemIcon;

    }
    public void ItemUseFromSimpleItemMenu(int _index)
    {
        Debug.Log("ItemUseFromSimpleItemMenu");
        ItemList target_item = SimpleItemWithObjects[SimpleMenuUIObjects[_index]];
        ItemBelongingScript item_belonging_script = null;
        if(target_item == null)
        {
            return;
        }
        if (item_menu_script.PuttingMenuItemsAndBelongingGameObjects.ContainsKey(target_item))
        {
            item_belonging_script = item_menu_script.PuttingMenuItemsAndBelongingGameObjects[target_item].gameObject.GetComponent<ItemBelongingScript>();
            Debug.Log(item_menu_script.PuttingMenuItemsAndBelongingGameObjects[target_item]);
            if(item_belonging_script != null)
            {
                GameObject TargetSetObject = ObjectsFindByItemList(target_item);

                Image TargetImage = TargetSetObject.GetComponent<Image>();
                TargetImage.sprite = target_item.ItemIcon;
                if (item_belonging_script.ItemBelongingsCount - 1 <= 0)
                {
                    ObjectsReplace(target_item);
                }
                Debug.Log("Use‚µ‚½‚Í‚¸‚¤‚¤‚¤‚¤");
                item_belonging_script.ItemStatusSetToTarget();

                

            }

        }

    }
    private void ObjectsReplace(ItemList itemList)
    {
        Debug.Log("ObjectReplace");
        List<GameObject> TargetItemGameObjectKey = new List<GameObject>();
        int _index = 0;
        foreach(KeyValuePair<GameObject, ItemList> item_with_object in SimpleItemWithObjects)
        {
            if(item_with_object.Value == itemList)
            {
                item_with_object.Key.gameObject.GetComponent<Image>().sprite = null;
                TargetItemGameObjectKey.Add(item_with_object.Key);
            }
            _index += 1;
        }
        for (int i = 0; i < TargetItemGameObjectKey.Count; i++)
        {
            SimpleItemWithObjects[TargetItemGameObjectKey[i]] = null;
        }
    }
    private GameObject ObjectsFindByItemList(ItemList item_list)
    {
        foreach(KeyValuePair<GameObject, ItemList> object_with_item in SimpleItemWithObjects)
        {
            if (object_with_item.Value == item_list)
            {
                return object_with_item.Key;
            }
        }
        return null;
    }
}
