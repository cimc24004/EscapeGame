using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackedEvent : MonoBehaviour
{
    public GameObject Enemy;
    Rigidbody2D rigid;
    // Start is called before the first frame update
    void Start()
    {
        rigid = Enemy.GetComponent<Rigidbody2D>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }



}
