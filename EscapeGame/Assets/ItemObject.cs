using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using UnityEngine.InputSystem;
public class ItemObject : MonoBehaviour
{
    public ItemList item_list;
    private SpriteRenderer sprite_renderer;
    private GameObject GameController;
    private ItemDatabaseController item_database_controller;
    private bool OnPlayer;
    private PlayerInput player_input;
    // Start is called before the first frame update
    void Start()
    {
        sprite_renderer = this.gameObject.GetComponent<SpriteRenderer>();
        GameController = GameObject.FindWithTag("GameController");
        item_database_controller = GameObject.FindWithTag("ItemController").GetComponent<ItemDatabaseController>();
        player_input = GameController.GetComponent<PlayerInput>();
        if (item_list != null)
        {
            this.Set();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (OnPlayer)
        {
            if (player_input.currentActionMap["DecideUIAction"].triggered)
            {
                item_database_controller.ItemAdd(this.item_list);
                Destroy(this.gameObject);
            }
        }
    }
    [Button("‰æ‘œ‚Æ‚©ƒZƒbƒg")]
    private void Set()
    {
        this.gameObject.name = $"ItemObject: {item_list.ItemName}({(int)Random.Range(0, 9999999)})";
        sprite_renderer.sprite = item_list.ItemIcon;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            OnPlayer = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            OnPlayer = false;
        }
    }
}
