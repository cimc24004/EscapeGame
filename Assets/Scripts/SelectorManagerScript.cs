using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class SelectorManagerScript : MonoBehaviour
{
    SelectorManagerScript selector_manager_script;
    public GameObject lastSelectedObject;
    Button select_button;
    Selectable select_selectable;

    static public SelectorManagerScript instance;

    // Start is called before the first frame update
    void Start()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        Debug.Log( EventSystem.current.currentSelectedGameObject);
        if(EventSystem.current.currentSelectedGameObject == null){
            if(select_button != null || select_selectable !=  null){
                Debug.Log(EventSystem.current.gameObject);
                EventSystem.current.SetSelectedGameObject(lastSelectedObject);
            }
        }else{
            lastSelectedObject = EventSystem.current.currentSelectedGameObject;
            if(lastSelectedObject != null){
                select_button = lastSelectedObject.GetComponent<Button>();
                select_selectable = lastSelectedObject.GetComponent<Selectable>();
            }

        }
    }
}
