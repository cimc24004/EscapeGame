using System.Net;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Sirenix.OdinInspector;
public class LookAtTarget : SerializedMonoBehaviour
{
    public enum Status{
        Value,
        Target
    }
    public Status status;
    public GameObject Target;
    [HideIf("status", Status.Value)]
    public GameObject TargetPointObject;

    [ShowIf("status", Status.Value)]
    
    public string TargetValueTag;

    public bool LookEnd;

    public float LookSpeed = 1.5f;

    float time;

    public float Regulation;

    
    // Start is called before the first frame update
    void Start()
    {
        if(TargetPointObject != null){
            Target = TargetPointObject;
        }else{
            Target = GameObject.FindWithTag(TargetValueTag);
        }

        
    }

    // Update is called once per frame
    void FixedUpdate()
    {

        float aim = DirectionToTarget.Aim(this.gameObject, Target);
        this.transform.DORotate(new Vector3(0, 0, aim + Regulation), LookSpeed)
        .SetLink(this.gameObject).SetEase(Ease.Linear).OnComplete(() => {
            time += Time.deltaTime;
            if(time > 1f){
                LookEnd = true;
            }
        });

        if(!LookEnd){

        }else{
                this.transform.DOKill();
        }

    }
}
