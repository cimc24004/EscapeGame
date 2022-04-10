using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
public class ScrollingBySelectObject : MonoBehaviour
{

    public GameObject TargetParent;


    public List<GameObject> game_lists;
    List<GameObject> children = new List<GameObject>();

    public GameObject TargetMoveObject;
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        // if(game_lists.Count != 0 && game_lists != null && EventSystem.current.currentSelectedGameObject != null){
        //     if(game_lists.Contains(EventSystem.current.currentSelectedGameObject.gameObject)){
        //         TargetMoveObject.transform.position = new Vector2(TargetMoveObject.transform.position.x,
        //                                                           EventSystem.current.currentSelectedGameObject.transform.position.y);
        //     }
        // }
    }

    public void ChildItemSet(){
        if(children != null){
            children.Clear();
        }
        foreach(Transform child in TargetParent.transform){
            children.Add(child.gameObject);
        }
        game_lists = children;
    }
}
