using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class ButtonSelectAndClick : MonoBehaviour
{
    public KeyCode ButtonClickKey;
    Button my_button;

    EventTrigger event_trigger;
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
            my_button.onClick.Invoke();
        }
    }
}
