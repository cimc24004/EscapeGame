using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using System.Linq;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class ItemDatabaseController : SerializedMonoBehaviour
{
    public class ItemPrefabObjectUIWithCurrentCount
    {
        public int current_item_count;
        public GameObject ItemUI;
        public ItemPrefabObjectUIWithCurrentCount(GameObject _item_ui, int _item_count)
        {
            this.current_item_count = _item_count;
            this.ItemUI = _item_ui;
        }
    }
    public class ItemListWithImage
    {
        public ItemList item_list;
        public Image image;
    }
    public class SimpleItemsUIPositionInformations
    {
        public GameObject TargetObject;
        public Vector3 position;
        public float Width;
        public float Height;
    }
    public Dictionary<ItemList, ItemPrefabObjectUIWithCurrentCount> item_lists = new Dictionary<ItemList, ItemPrefabObjectUIWithCurrentCount>();

    public GameObject items;
    public GameObject ItemUIPrefab;
    public GameObject ItemMenu;
    public List<ItemListWithImage> Simpleitems = new List<ItemListWithImage>{
        {null },
        {null },
        {null }
    };
    public List<SimpleItemsUIPositionInformations> SimpleItemsUIPositions;
    private GameObject GameController;
    private GameObject Player;
    private CharactorMovePermit player_move_permit;
    private PlayerInput player_input;
    private RectTransform rect_tranform__menu;
    private Vector3 DefaultRectTransformItemMenu;
    private bool item_menu_opended;
    private void Start()
    {
        GameController = GameObject.FindWithTag("GameController");
        player_input = GameController.GetComponent<PlayerInput>();
        rect_tranform__menu = ItemMenu.GetComponent<RectTransform>();
        Player = GameObject.FindWithTag("Player");
        player_move_permit = Player.GetComponent<CharactorMovePermit>();
        DefaultRectTransformItemMenu = rect_tranform__menu.anchoredPosition;
        foreach(ItemListWithImage item_list_with_image in Simpleitems)
        {
            SimpleItemsUIPositionInformations simple_item_information = new SimpleItemsUIPositionInformations();
            RectTransform parent_rect_transform = item_list_with_image.image.transform.parent.transform as RectTransform;
            simple_item_information.position = new Vector2(parent_rect_transform.transform.position.x - 300, parent_rect_transform.transform.position.y - 300);
            simple_item_information.Width = item_list_with_image.image.rectTransform.GetWidth();
            simple_item_information.Height = item_list_with_image.image.rectTransform.GetHeight();
            simple_item_information.TargetObject = item_list_with_image.image.gameObject;
            SimpleItemsUIPositions.Add(simple_item_information);
        }
    }
    private void Update()
    {
        if (player_input.currentActionMap["ItemMenuOpen"].triggered)
        {
            if (!item_menu_opended)
            {
                player_move_permit.StopGO();
                rect_tranform__menu.anchoredPosition = new Vector2(DefaultRectTransformItemMenu.x, 0);
                item_menu_opended = true;
            }
            else
            {
                player_move_permit.MoveGO();
                rect_tranform__menu.anchoredPosition = DefaultRectTransformItemMenu;
                item_menu_opended = false;
            }
        }
        if (player_input.currentActionMap["ItemUse_1"].triggered)
        {
            this.ItemUseFromSimpleMenu(0);
        }
        if (player_input.currentActionMap["ItemUse_2"].triggered)
        {
            this.ItemUseFromSimpleMenu(1);
        }
        if (player_input.currentActionMap["ItemUse_3"].triggered)
        {
            this.ItemUseFromSimpleMenu(2);
        }
    }
    public void ItemAdd(ItemList item_list)
    {
        if (item_lists.ContainsKey(item_list))
        {
            item_lists[item_list].current_item_count += 1;
            item_lists[item_list].ItemUI.GetComponent<ItemUI>().CurrentItemCount = item_lists[item_list].current_item_count;
        }
        else
        {
            GameObject item = Instantiate(ItemUIPrefab, this.transform.position, Quaternion.identity, items.transform);
            ItemUI item_ui = item.GetComponent<ItemUI>();
            item_ui.item_list = item_list;
            item_ui.CurrentItemCount = 1;
            item_lists.Add(item_list, new ItemPrefabObjectUIWithCurrentCount(item, item_ui.CurrentItemCount));
        }
    }
    public void ItemUse(ItemList item_list)
    {
        if (item_lists.ContainsKey(item_list))
        {
            item_lists[item_list].current_item_count -= 1;
            if (item_lists[item_list].current_item_count <= 0)
            {
                Destroy(item_lists[item_list].ItemUI);
            }
        }
        else
        {
            Debug.Log("‚»‚ÌƒAƒCƒeƒ€‚Í‚È‚¢‚ñ‚â‚Å");
        }

    }
    public void ItemUseFromSimpleMenu(int index)
    {
        Debug.Log(Simpleitems[index].item_list);
        if (Simpleitems[index].item_list != null)
        {
            this.ItemUse(Simpleitems[index].item_list);
        }
    }
    public void SimpleItemMenuSet(ItemList item_list, int index)
    {
        Simpleitems[index].item_list = item_list;
        Simpleitems[index].image.sprite = item_list.ItemIcon;
    }
}
