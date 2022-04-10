using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
public class PanelInItems : MonoBehaviour
{
    public GameObject ItemBuyUI;

    public GameObject ScrollBar;

    public GameObject ShopCanvas;
    public void ItemBuyUIDisplay(){
      ItemBuyUI.SetActive(true);
    }

}
