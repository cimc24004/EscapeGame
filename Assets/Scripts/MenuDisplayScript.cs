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
    public Toggle menu_toggle;
    public bool Once = true;

    bool once_select = false;
    public ButtonSelectMine button_select_mine;
    

    SelectorManagerScript selector_manager;
    // Start is called before the first frame update
    void Start()
    {
        menu_toggle = MenuObject.GetComponent<Toggle>();
        selector_manager = GameObject.FindWithTag("SelectorManager").GetComponent<SelectorManagerScript>();
        if(MenuObject == null)
        {
            Debug.LogError("MenuObjectをセットしてください！！！！");
        }
        MenuObject.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(MenuDisplayKey))
        {
            if(menu_toggle != null)
            {
                MenuDisplay();
            }
        }
        Debug.Log("SelectNowObject: " + EventSystem.current.currentSelectedGameObject);
        if (Display && !once_select)
        {
            Debug.Log("Selectされるよ ないから");
            // button_select_mine.SelectGO();
            Debug.Log("ButtonSelectMineはありまーす！:" + button_select_mine);
            button_select_mine.GetComponent<CharactorDetailSet>().SetDetail();
        }

    }


    public void MenuDisplay()
    {
        
        if (!Display)
        {
            Debug.Log("Selectされるはずよ");
            // button_select_mine.SelectGO();
            if (Time.timeScale == 1.0f)
            {
                Time.timeScale = 0;
            }
            menu_toggle.isOn = true;
            Display = true;
            Once = true;
            if(selector_manager.lastSelectedObject == null){
                EventSystem.current.SetSelectedGameObject(button_select_mine.gameObject);
            }
            if(EventSystem.current.currentSelectedGameObject != null){
                EventSystem.current.currentSelectedGameObject.GetComponent<Animator>().SetTrigger("Selected");
            }
            // selector_manager.lastSelectedObject = button_select_mine.gameObject;
            once_select = true;
        }
        else
        {
            if (Time.timeScale == 0f)
            {
                Time.timeScale = 1f;
            }
            EventSystem.current.SetSelectedGameObject(null);
            menu_toggle.isOn = false;
            Display = false;
            once_select = false;
        }
    }
}
