using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class SelectorManagerScript : MonoBehaviour
{
    SelectorManagerScript selector_manager_script;

    public List<GameObject> SelectObjectsHistory;
    public GameObject lastSelectedObject;
    Button select_button;
    Selectable select_selectable;

    public static SelectorManagerScript instance;
    public GameObject SelectButtonFixedObject;

    void Awake()
    {
        instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        if(SelectButtonFixedObject != null){
            //ボタンセレクト固定
            // EventSystem.current.SetSelectedGameObject(SelectButtonFixedObject);
        }

        if(EventSystem.current.currentSelectedGameObject == null){
            if(select_button != null || select_selectable !=  null){
                // EventSystem.current.SetSelectedGameObject(lastSelectedObject);
            }
        }else{
            if(EventSystem.current.currentSelectedGameObject != null){
                if(lastSelectedObject != EventSystem.current.currentSelectedGameObject){
                    SelectObjectsHistory.Add(EventSystem.current.currentSelectedGameObject);
                }
            }
            lastSelectedObject = EventSystem.current.currentSelectedGameObject;
            if(lastSelectedObject != null){
                

                select_button = lastSelectedObject.GetComponent<Button>();
                select_selectable = lastSelectedObject.GetComponent<Selectable>();
            }

        }
    }
    public void SelectButtonFixed(GameObject _TargetObject = null, bool _fixed_mode = true){
        if(_fixed_mode){
            SelectButtonFixedObject = _TargetObject;
        }else{
            SelectButtonFixedObject = null;
        }
    }
}
