using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum VectorFloatMode
{
    X,
    Y,
    save
}

public class VectorFloatScript : MonoBehaviour
{
    public Vector3 Vector;
    public VectorFloatMode VectorFloatMode;
    // Start is called before the first frame update
    void Start()
    {
        Vector.x = this.transform.localScale.x;
        Vector.y = this.transform.localScale.y;
        Vector.z = this.transform.localScale.z;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public float ReturnKey(VectorFloatMode x_or_y)
    {
        if(x_or_y == VectorFloatMode.X)
        {
            return Input.GetAxisRaw("Horizontal");
        }
        else
        {
            return Input.GetAxisRaw("Vertical");
        }
    }
}
