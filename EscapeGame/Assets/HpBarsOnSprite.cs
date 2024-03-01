using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class HpBarsOnSprite : MonoBehaviour
{
    public GameObject TargetMaskHPRedMoveObject;
    public GameObject TargetMaskHPYellowMoveObject;

    private Vector3 DefaultLocalScale;
    private Vector3 ParentLocalScale;
    private int ParentVector = 1;
    private void Start()
    {
        DefaultLocalScale = this.gameObject.transform.localScale;
    }
    private void Update()
    {
        ParentLocalScale = this.transform.parent.localScale;
        if (ParentLocalScale.x >= 0)
        {
            ParentVector = 1;
        }
        else if(ParentLocalScale.x < 0)
        {
            ParentVector = -1;
        }
        this.gameObject.transform.localScale = new Vector3(DefaultLocalScale.x * ParentVector, DefaultLocalScale.y, DefaultLocalScale.z);
    }
    public void HPSet(float HP)
    {
        TargetMaskHPRedMoveObject.transform.DOScaleX(HP / 100, 0.1f).SetEase(Ease.Linear).SetLink(this.gameObject).SetUpdate(true).OnComplete(() => { 
            TargetMaskHPYellowMoveObject.transform.DOScaleX(HP / 100, 0.5f).SetEase(Ease.Linear).SetLink(this.gameObject).SetUpdate(true).SetDelay(0.5f);
        });

    }
}
