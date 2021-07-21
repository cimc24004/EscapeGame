using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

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
                if (!Display)
                {
                    if (Time.timeScale == 1.0f)
                    {
                        Time.timeScale = 0;
                    }
                    menu_toggle.isOn = true;
                    Display = true;
                    Once = true;
                    button_select_mine.SelectGO();

                }
                else
                {
                    if (Time.timeScale == 0f)
                    {
                        Time.timeScale = 1f;
                    }
                    menu_toggle.isOn = false;
                    Display = false;
                    button_select_mine.SelectGO();
                }
            }
        }
    }
}
