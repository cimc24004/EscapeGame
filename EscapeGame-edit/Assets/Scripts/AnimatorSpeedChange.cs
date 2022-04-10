using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatorSpeedChange : MonoBehaviour
{
    [Range(0,Mathf.Infinity)]
    public float speed = 1f;
    Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        animator = this.gameObject.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        animator.speed = this.speed;
    }
}
