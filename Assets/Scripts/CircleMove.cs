using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CircleMove : MonoBehaviour
{
    public float speed;
    public float radius;
    public Vector3 defPosition;
    float y;
    float x;
    private void Start()
    {
        defPosition = this.transform.position;
    }

    private void FixedUpdate()
    {
        CircleMoveGo();
    }

    public void CircleMoveGo()
    {
        x = radius * Mathf.Sin(Time.time * speed);
        y = radius * Mathf.Cos(Time.time * speed);
        //transform.position = new Vector3(x + defPosition.x, defPosition.y + y, defPosition.z);
        transform.Translate(x * 0.03f, y * 0.03f, defPosition.z);
    }

    public void DefaultPositionSet()
    {
        transform.position = new Vector3(defPosition.x, defPosition.y, defPosition.z);
    }
}
