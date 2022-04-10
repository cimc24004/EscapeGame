using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PositionFIxedByOption : MonoBehaviour
{
    public bool PositionX;
    public bool PositionY;
    public bool PositionZ;
    private Vector3 DefaultPosition;
    // Start is called before the first frame update
    void Start()
    {
        DefaultPosition = this.gameObject.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (PositionX)
        {
            this.transform.position = new Vector3(DefaultPosition.x, this.transform.position.y, this.transform.position.z);
        }
        if (PositionY)
        {
            this.transform.position = new Vector3(this.transform.position.x, DefaultPosition.y, this.transform.position.z);
        }
        if (PositionZ)
        {
            this.transform.position = new Vector3(this.transform.position.x, this.transform.position.y, DefaultPosition.z);
        }
    }
}
