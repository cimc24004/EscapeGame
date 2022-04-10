using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeadCheckScript : MonoBehaviour
{
    private Collider2D my_collider;

    public bool HeadHit;

    public string TargetHitName = "Climb";

    public GameObject HitObject;
    public GameObject ChildMoveObject;

    // Start is called before the first frame update
    void Start()
    {
        my_collider = this.gameObject.GetComponent<Collider2D>();
    }

    // Update is called once per frame
    void Update()
    {
    }
    void OnTriggerStay2D(Collider2D other)
    {
        if(other.gameObject.tag == TargetHitName){
            Debug.Log("HittingClimbCollideer--------------");
            HeadHit = true;
            HitObject = other.gameObject;
            ChildMoveObject = HitObject.transform.GetChild(0).gameObject;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == TargetHitName){
            Debug.Log("HittingClimbCollideerExittttttt--------------");
            HeadHit = false;
            ChildMoveObject = null;
            HitObject = null;
        }    
    }
}
