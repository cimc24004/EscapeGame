using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class ButtonSelectMine : MonoBehaviour
{
    public bool SelectNow;
    public bool StartSelect;
    Button my_button;
    Selectable my_selectable;
    EventTrigger event_trigger;

    public bool TestSelect;

    // Start is called before the first frame update
    void Start()
    {
        my_button = this.gameObject.GetComponent<Button>();
        my_selectable = this.gameObject.GetComponent<Selectable>();
        event_trigger = this.gameObject.GetComponent<EventTrigger>();
        if (StartSelect)
        {
            // SelectGO();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (TestSelect)
        {
            my_selectable.Select();

        }
        if(EventSystem.current.currentSelectedGameObject != null){
            if(EventSystem.current.currentSelectedGameObject == this.gameObject){
                SelectNow = true;
            }else{
                SelectNow = false;
            }
        }
    }

    public void SelectGO()
    {
        if (my_button != null || my_selectable != null)
        {
            EventSystem.current.SetSelectedGameObject(this.gameObject);
        }
    }

}
