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

    public ButtonSelectMine button_select_mine;

    // Start is called before the first frame update
    void Start()
    {
        menu_toggle = MenuObject.GetComponent<Toggle>();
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
        if (Display)
        {
            if (EventSystem.current.currentSelectedGameObject == null)
            {
                button_select_mine.SelectGO();
            }
        }
    }


    public void MenuDisplay()
    {

        if (!Display)
        {
            Debug.Log("Selectされるはずよ");
            button_select_mine.SelectGO();
            if (Time.timeScale == 1.0f)
            {
                Time.timeScale = 0;
            }
            menu_toggle.isOn = true;
            Display = true;
            Once = true;

        }
        else
        {
            if (Time.timeScale == 0f)
            {
                Time.timeScale = 1f;
            }
            menu_toggle.isOn = false;
            Display = false;
        }
    }
}
