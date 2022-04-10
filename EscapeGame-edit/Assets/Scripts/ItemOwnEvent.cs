using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemOwnEvent : MonoBehaviour
{
    public enum ItemClickEventKinds{
        Shop
    }

    public ItemClickEventKinds item_click_events;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnItemIconClick(){
        //ItemIconをクリックしたらのイベントを書く
        
    }
}
