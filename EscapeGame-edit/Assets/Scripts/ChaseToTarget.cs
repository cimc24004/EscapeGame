using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChaseToTarget : MonoBehaviour
{
    [Header("追いかけるゲームオブジェクト")]
    public GameObject ChaseTarget;
    [Header("ついてこさせるゲームオブジェクト")]
    public GameObject TakeTarget;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(TakeTarget != null){
            TakeTarget.transform.position = this.transform.position;
            TakeTarget.transform.localScale = this.transform.localScale;
        }else if(ChaseTarget != null){
            this.transform.position = ChaseTarget.transform.position;
            this.transform.localScale = ChaseTarget.transform.localScale;
        }

    }
}
