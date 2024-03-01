using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoAffectByParentLocalScale : MonoBehaviour
{
    Vector3 MyLocalScale;
    Vector3 ParentLossyScale;
    // Start is called before the first frame update
    void Start()
    {
        MyLocalScale = this.transform.localScale;
        ParentLossyScale = this.transform.parent.lossyScale;

    }

    // Update is called once per frame
    void Update()
    {
        this.transform.localScale
        = new Vector3(
            MyLocalScale.x / ParentLossyScale.x,
            MyLocalScale.y / ParentLossyScale.y,
            MyLocalScale.z / ParentLossyScale.z);
    }
}
