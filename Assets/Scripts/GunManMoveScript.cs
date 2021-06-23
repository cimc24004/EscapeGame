using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunManMoveScript : MonoBehaviour
{
    Animator anim;
    Rigidbody2D rigid;

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        rigid = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
