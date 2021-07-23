using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossInitStatusSet : MonoBehaviour
{
    GameObject Boss;
    Rigidbody2D Boss_rigid;
    // Start is called before the first frame update
    void Start()
    {
        Boss = GameObject.FindWithTag("Boss");
        Boss_rigid = Boss.GetComponent<Rigidbody2D>();
        Boss_rigid.bodyType = RigidbodyType2D.Static;
    }
    public void BodyTypeChange(RigidbodyType2D type)
    {
        Debug.Log(Boss);
        Boss_rigid.bodyType = type;
    }

}
