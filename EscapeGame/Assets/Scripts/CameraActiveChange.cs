using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraActiveChange : MonoBehaviour
{
    public float default_position_z = -10;
    public float target_position_z = 0;
    private void Start()
    {
    }
    public void SetActive(bool _active)
    {
        if (_active == true)
        {
            this.gameObject.transform.position = new Vector3(this.transform.position.x, this.transform.position.y, default_position_z);
        }
        else
        {
            this.gameObject.transform.position = new Vector3(this.transform.position.x, this.transform.position.y, target_position_z);
        }
    }
}
