using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundCheckScript : MonoBehaviour
{
    public bool Ground = false;
    public bool MoveFloorMode = false;
    GameObject MoveFloor;
    public GameObject DefaultParentGame;
    // Start is called before the first frame update
    void Start()
    {
        DefaultParentGame = transform.parent.parent.gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        if (MoveFloorMode)
        {
            this.transform.parent.SetParent(MoveFloor.transform);
        }else if (!MoveFloorMode)
        {
            Debug.Log("MoveFloorMode: False");
          this.transform.parent.SetParent(DefaultParentGame.transform);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {

        if(collision.gameObject.tag == "Ground") {
            Ground = true;
        }
        if(collision.gameObject.tag == "MoveFloor")
        {
            MoveFloor = collision.gameObject;
            Ground = true;
            MoveFloorMode = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Ground")
        {
            Ground = false;
        }
        if (collision.gameObject.tag == "MoveFloor")
        {
            Ground = false;
            MoveFloorMode = false;
        }
    }
}
