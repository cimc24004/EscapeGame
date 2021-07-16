using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class ButtonSelectAndClickKey : MonoBehaviour
{
    public KeyCode ButtonClickKey;
    Button my_button;
    // Start is called before the first frame update
    void Start()
    {
        my_button = this.gameObject.GetComponent<Button>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnSelectNow(BaseEventData eventData)
    {
        if (Input.GetKeyDown(ButtonClickKey))
        {
            my_button.onClick.Invoke();
        }
    }
}
