using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
public class MenuDisplayScript : MonoBehaviour
{
    public KeyCode MenuDisplayKey;


    public bool Display = false;
    public GameObject MenuObject;
    public KeyCode ItemMenuDisplayKey;

    public UnityEvent ItemMenuDisplayEvent;
    public Toggle menu_toggle;
    public bool Once = true;

    bool once_select = false;
    public ButtonSelectMine button_select_mine;
    
    public bool DisplayPermit = true;

    SelectorManagerScript selector_manager;

    GameControllerScript game_controller_script;
    // Start is called before the first frame update
    void Start()
    {
        menu_toggle = MenuObject.GetComponent<Toggle>();
        selector_manager = GameObject.FindWithTag("SelectorManager").GetComponent<SelectorManagerScript>();
        game_controller_script = GameObject.FindWithTag("GameController").GetComponent<GameControllerScript>();
        if(MenuObject == null)
        {
            Debug.LogError("MenuObjectをセットしてください！！！！");
        }
        MenuObject.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(MenuDisplayKey) && game_controller_script.PermitEscMenuOpen)
        {
            if(menu_toggle != null)
            {
                MenuDisplay();
            }
        }
        if(Input.GetKeyDown(ItemMenuDisplayKey) && game_controller_script.PermitTabMenuOpen){
            ItemMenuDisplayEvent.Invoke();
        }
    }


    public void MenuDisplay()
    {
        if(!DisplayPermit){
            return;
        }
        if (!Display)
        {
            // button_select_mine.SelectGO();
            if (Time.timeScale == 1.0f)
            {
                Time.timeScale = 0;
            }
            menu_toggle.isOn = true;
            Display = true;
            Once = true;
            // selector_manager.lastSelectedObject = button_select_mine.gameObject;
            once_select = true;
        }
        else
        {
            if (Time.timeScale == 0f)
            {
                Time.timeScale = 1f;
            }
            menu_toggle.isOn = false;
            Display = false;
            once_select = false;
        }
    }

    public void TimeScaleSetting(){
        if (Time.timeScale == 1.0f)
        {
            Time.timeScale = 0;
        }else if(Time.timeScale == 0f){
            Time.timeScale = 1.0f;
        }
    }
}
