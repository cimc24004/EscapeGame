using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMoveOpening : MonoBehaviour
{

    public float speed;

    public float VectorX;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        this.transform.position = new Vector3(this.transform.position.x + VectorX * speed, this.transform.position.y, this.transform.position.z);
    }
}
