using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageControllerScript : MonoBehaviour
{
    public bool MenuDisplayPermit = true;

    GameObject GameController;

    MenuDisplayScript menu_display;
    // Start is called before the first frame update
    void Start()
    {
        MenuDisplayPermitSend(MenuDisplayPermit);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void MenuDisplayPermitSend(bool permit){
        Debug.Log("Permit-------------------------------------------");
        GameController = GameObject.FindWithTag("GameController");
        //menu_display = GameController.GetComponent<MenuDisplayScript>();
        if(GameController != null){
            Debug.Log("MenuDisplayはDisplayPermitPermitにいれるよおおおおおおおおおおおおおおおおおおお");
            //menu_display.DisplayPermit = permit;
        }
    }
}
