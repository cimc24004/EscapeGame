using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundCameraMovement : MonoBehaviour
{
    public bool MovingPermit;
    public float speed;

    public float LateSpeed;
    public float x;
    public float y;

    public Vector3 MoveMaxPermit;
    public Vector3 MoveMinPermit;

    public Vector3 InitPosition;
    // Start is called before the first frame update
    void Start()
    {
        InitPosition = this.transform.position;
    }


    // Update is called once per frame


    private void FixedUpdate()
    {
        if(!MovingPermit){
            return;
        }
        if(x != 0)
        {
            transform.position = new Vector3(this.transform.position.x + (x * speed) * LateSpeed * Time.deltaTime, this.transform.position.y, this.transform.position.z);
            x = 0;
        }
        if (MoveMaxPermit.x <= this.transform.position.x)
        {
            //MAX‚©‚ç‚Í‚Ýo‚½‚ç
            this.transform.position = InitPosition;
        }
        if(MoveMinPermit.x >= this.transform.position.x)
        {
            this.transform.position = InitPosition;
        }

    }
}
