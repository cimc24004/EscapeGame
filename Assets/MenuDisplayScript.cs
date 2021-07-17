using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class MenuDisplayScript : MonoBehaviour
{
    public KeyCode MenuDisplayKey;
    bool Display = false;
    public GameObject MenuObject;
    Toggle menu_toggle;
    // Start is called before the first frame update
    void Start()
    {
        menu_toggle = MenuObject.GetComponent<Toggle>();
        if(MenuObject == null)
        {
            Debug.LogError("MenuObjectをセットしてください！！！！");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(MenuDisplayKey))
        {
            if(menu_toggle != null)
            {
                if (!menu_toggle.isOn)
                {
                    menu_toggle.isOn = true;
                }
                else
                {
                    menu_toggle.isOn = false;
                }
            }
        }
    }
}
