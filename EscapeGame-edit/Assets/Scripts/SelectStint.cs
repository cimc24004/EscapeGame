using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Linq;
public class SelectStint : MonoBehaviour
{
    public GameObject ParentToChildren;
    public List<GameObject> PermitStintSelectObjects;

    SelectorManagerScript selector_mamager_script;

    public bool ON = false;
    // Start is called before the first frame update
    void Start()
    {
        selector_mamager_script = GameObject.FindWithTag("SelectorManager").GetComponent<SelectorManagerScript>();
        Debug.Log(ParentToChildren.transform.childCount);
        foreach(Transform StintObject in ParentToChildren.transform){
            PermitStintSelectObjects.Add(StintObject.gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(ON){
            if(PermitStintSelectObjects != null && PermitStintSelectObjects.Count != 0){
                if(!PermitStintSelectObjects.Contains(EventSystem.current.currentSelectedGameObject)){
                    //セレクトしたオブジェクトの中で許可されてるオブジェクトたちがなかったら
                    GameObject TargetSelect = selector_mamager_script.SelectObjectsHistory[selector_mamager_script.SelectObjectsHistory.Count - 1];
                    if(TargetSelect != null){
                        Selectable target_selectable = TargetSelect.GetComponent<Selectable>();
                        target_selectable.Select();
                    }
                    
                }
            }

        }
    }

}
