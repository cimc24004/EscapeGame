using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Events;

public class ButtonSelectAndClickKey : MonoBehaviour
{
    public KeyCode ButtonClickKey;
    Button my_button;
    PlayerSelectScript player_select_script;
    EventTrigger event_trigger;
    [SerializeField]
    public UnityEvent ClickEvent;
    // Start is called before the first frame update
    void Start()
    {
        my_button = this.gameObject.GetComponent<Button>();
        event_trigger = this.gameObject.GetComponent<EventTrigger>();
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void OnSelectNow()
    {
        if (Input.GetKeyDown(ButtonClickKey))
        {
            if(my_button != null)
            {
                my_button.onClick.Invoke();
            }
            else
            {
                if(ClickEvent != null)
                {
                    ClickEvent.Invoke();
                }
            }
        }
    }
}
