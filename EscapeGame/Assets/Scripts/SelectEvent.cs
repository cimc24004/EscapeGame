using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
public class SelectEvent : MonoBehaviour
{
    public bool SelectAnimationOn;

    Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        animator = this.gameObject.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnSelectNow(){
        Debug.Log("Selectされた！！！！！！！！From SelectEvent");
        if(animator == null){
            animator = this.gameObject.GetComponent<Animator>();
        }
        if(SelectAnimationOn){
            animator.SetTrigger("Selected");
        }
    }
}
