using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuOpenScript : MonoBehaviour
{
    GameObject GameController;
    MenuDisplayScript menu_display_script;
    // Start is called before the first frame update
    void Start()
    {
        GameController = GameObject.FindWithTag("GameController");
        menu_display_script = GameController.GetComponent<MenuDisplayScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnClick()
    {
        if(menu_display_script != null)
        {
            menu_display_script.MenuDisplay();
        }
    }
}
