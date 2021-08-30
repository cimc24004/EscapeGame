using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundCameraMovement : MonoBehaviour
{
    public bool MovingPermit;
    public float speed;
    public float x;
    public float y;

    public Vector3 MoveMaxPermit;
    public Vector3 MoveMinPermit;

    public Vector3 InitPosition;

    Camera MainCamera;
    
    GameObject Player;
    // Start is called before the first frame update
    void Start()
    {
        InitPosition = this.transform.position;

        MainCamera = Camera.main;

        Player = GameObject.FindWithTag("Player");
    }


    // Update is called once per frame


    private void FixedUpdate()
    {
        if(!MovingPermit){
            return;
        }
        if(Player == null){
            Player = GameObject.FindWithTag("Player");
        }
        Vector3 TargetPosition = new Vector3(Player.transform.position.x, Player.transform.position.y, this.transform.position.z);
        Debug.Log("TargetPosition: " + TargetPosition);
        Debug.Log("MyPosition: " + this.transform.position);
            transform.position = new Vector3(this.transform.position.x + Player.GetComponent<Rigidbody2D>().velocity.x * speed * Time.deltaTime, this.transform.position.y, this.transform.position.z);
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
