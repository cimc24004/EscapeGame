using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemUI : MonoBehaviour
{
    public ItemList item_list;
    public int CurrentItemCount;
    public Text ItemNameTextUI;
    public Text ItemDescriptionTextUI;
    public Text ItemCountTextUI;
    private bool Dragging;
    private RectTransform rect_transform;
    private GameObject Parent;
    private ItemDatabaseController item_database_controller;
    // Start is called before the first frame update
    void Start()
    {
        rect_transform = this.gameObject.GetComponent<RectTransform>();
        item_database_controller = GameObject.FindWithTag("ItemController").GetComponent<ItemDatabaseController>();
        this.gameObject.GetComponent<Image>().sprite = item_list.ItemIcon;
        Parent = this.gameObject.transform.parent.gameObject;
        ItemNameTextUI.text = item_list.ItemName;
        ItemDescriptionTextUI.text = item_list.ItemDescription;
        ItemCountTextUI.text = $"Å~{this.CurrentItemCount.ToString()}";
    }

    // Update is called once per frame
    void Update()
    {
        if (Dragging)
        {
            rect_transform.position = Input.mousePosition;
        }
        //if (Input.GetMouseButtonDown(0))
        //{
        //    Debug.Log(Input.mousePosition);
        //    foreach (ItemDatabaseController.SimpleItemsUIPositionInformations information in item_database_controller.SimpleItemsUIPositions)
        //    {
        //        if (Input.mousePosition.x <= (information.position.x + information.Width) && Input.mousePosition.y <= (information.position.y + information.Height) && Input.mousePosition.x >= (information.position.x) && Input.mousePosition.y >= information.position.y)
        //        {
        //            Debug.Log("BOXÇ»Ç¢Ç≈Ç∑");
        //        }
        //    }
        //}
    }
    public void OnDrag()
    {
        Dragging = true;
        Debug.Log("Draggingg--------");
    }
    public void OnDrop()
    {
        Dragging = false;
        foreach(ItemDatabaseController.SimpleItemsUIPositionInformations information in item_database_controller.SimpleItemsUIPositions)
        {
            if (Input.mousePosition.x <= (information.position.x + information.Width) && Input.mousePosition.y <= (information.position.y + information.Height) && Input.mousePosition.x >= (information.position.x) && Input.mousePosition.y >= information.position.y)
            {
                Debug.Log("BOXÇ»Ç¢Ç≈Ç∑");
                this.gameObject.transform.SetParent(information.TargetObject.transform);
                information.TargetObject.GetComponent<Image>().sprite = this.item_list.ItemIcon;
                return;
            }
            else
            {
                this.gameObject.transform.SetParent(null);
                this.gameObject.transform.SetParent(Parent.transform);
            }
        }



        Debug.Log("Dropped");
    }
}
