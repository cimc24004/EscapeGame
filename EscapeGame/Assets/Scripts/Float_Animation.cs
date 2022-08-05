using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class Float_Animation : MonoBehaviour
{
    private Vector2 DefaultPosition;
    public float MoveRange;
    // Start is called before the first frame update
    void Start()
    {
        DefaultPosition = this.transform.position;
        this.transform.DOMoveY(DefaultPosition.y + MoveRange, 1).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo).SetLink(this.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
    }
}
