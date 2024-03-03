using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class KeyAnimation : MonoBehaviour
{
    public float strong;
    private Vector2 default_position;
    private Vector2 position_now;
    private RectTransform rect_transform;
    public float range;
    public bool move = true;
    public int VectorY;
    // Start is called before the first frame update
    void Start()
    {
        rect_transform = this.gameObject.GetComponent<RectTransform>();
        default_position = rect_transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        position_now = rect_transform.position;
        if (move)
        {
            if(position_now.y >= (default_position.y + range))
            {
                VectorY = -1;
            }
            else if(position_now.y < (default_position.y - range))
            {
                VectorY = 1;
            }
        }
        else
        {
            VectorY = 0;
        }
    }
    private void FixedUpdate()
    {
        this.transform.Translate(new Vector2(0,(VectorY * (0.01f + strong) )));
    }
}
