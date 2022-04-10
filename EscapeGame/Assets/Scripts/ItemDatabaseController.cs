using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
    using UnityEditor;
#endif
using Sirenix.OdinInspector;
using System.Linq;
// [System.Serializable]
public class ItemDatabaseController : SerializedMonoBehaviour
{   
    public Dictionary<int, ItemList> items = new Dictionary<int ,ItemList>();
    List<ItemList> item_saves;
    public float UsedFromWaitTime = 0;
    #if UNITY_EDITOR
        public string[] ItemPath;
        [Button("Itemを更新。")]
        public void ItemUpdateFromFolder(){
            items.Clear();
            foreach(string item_path in ItemPath){
                // string path = Application.dataPath + item_path;
                
                var guids = AssetDatabase.FindAssets("" , new string[]{item_path});

                var pathList = guids.ToList().Select(guid => AssetDatabase.GUIDToAssetPath(guid)).Distinct();

                var scriptable = pathList.Select(path => AssetDatabase.LoadAssetAtPath(path, typeof(ItemList)) as ItemList);

                item_saves = scriptable.ToList();
                foreach(ItemList item_list in item_saves){
                    Debug.Log("ItemIconAll: " + item_list.ItemIcon);
                    items.Add(items.Count + 1, item_list);
                }
            }
            // EditorUtility.SetDirty();
            // AssetDatabase.SaveAssets();


        }
    #endif
    [OnInspectorInit]
    private void CreateData(){
        // items.GetO
    }
    // Start is called before the first frame update
    void Start()
    {
        // foreach(ItemStatus item in items.Values){
        //     ItemAdd(item);
        // }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public ItemList ItemGetFromIndex(int index){
        return items[index];
    }
    public ItemList ItemSearchByQuery(string query){
        foreach(ItemList itemlist in items.Values){
            if(itemlist.ItemName == query){
                return itemlist;
            }
        }
        return null;
    }

    public void ItemAdd(ItemList item_list){
        items.Add(items.Count, item_list);
    }
}
