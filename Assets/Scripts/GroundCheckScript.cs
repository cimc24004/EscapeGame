using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundCheckScript : MonoBehaviour
{
    public enum ParentNullOrParentExits
    {
        ParentNull,
        ParentExits
    }
    public bool Ground = false;
    public bool usually_ground = false;
    public bool MoveFloorMode = false;
    public bool FloatFloorMode = false;
    public bool PermitDownFromFloor;
    GameObject MoveFloor;
    public ParentNullOrParentExits parent_null_or;
    public GameObject DefaultParentGame;
    public bool KeyDownFloor;

    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {

        if (MoveFloorMode)
        {
            this.transform.parent.SetParent(MoveFloor.transform);
        }else if (!MoveFloorMode)
        {
          if(DefaultParentGame != null && parent_null_or == ParentNullOrParentExits.ParentExits)
          {
                this.transform.parent.SetParent(DefaultParentGame.transform);
          }
          else if(parent_null_or == ParentNullOrParentExits.ParentNull)
          {
                this.transform.parent.SetParent(null);
          }
        }

    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            Ground = true;
            usually_ground = true;
        }
        if (collision.gameObject.tag == "MoveFloor")
        {
            MoveFloor = collision.gameObject;
            Ground = true;
            MoveFloorMode = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            Ground = false;
            usually_ground = false;
        }
        if (collision.gameObject.tag == "MoveFloor")
        {
            Ground = false;
            MoveFloorMode = false;
        }
        if (collision.gameObject.tag == "FloatFloor")
        {
            Ground = false;
            if (collision.gameObject.GetComponent<FloatFloorScript>().PlayerDown)
            {
                PermitDownFromFloor = false;
            }

        }
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        Debug.Log("CollisionStay!!!!!--->>>>> " + collision.gameObject.name);
            if (collision.gameObject.tag == "Ground")
            {
                Ground = true;
                usually_ground = true;
            }
            if (collision.gameObject.tag == "MoveFloor")
            {
                MoveFloor = collision.gameObject;
                Ground = true;
                MoveFloorMode = true;
            }
        if(collision.gameObject.tag == "FloatFloor")
        {
            Ground = true;
            if (collision.gameObject.GetComponent<FloatFloorScript>().PlayerDown)
            {
                PermitDownFromFloor = true;
                this.gameObject.transform.parent.GetComponent<PlayerMoveScript>().FloatFloor = collision.gameObject;
            }

        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        Debug.Log("EDITOBject---->>>>" + collision.gameObject);
        if(collision.gameObject.tag == "Ground")
        {
            Ground = false;
            usually_ground = false;
        }
        if (collision.gameObject.tag == "MoveFloor")
        {
            Ground = false;
            MoveFloorMode = false;
        }
        if (collision.gameObject.tag == "FloatFloor")
        {
            Ground = false;
            if (collision.gameObject.GetComponent<FloatFloorScript>().PlayerDown)
            {
                PermitDownFromFloor = false;
                collision.gameObject.GetComponent<PlatformEffector2D>().enabled = true;
                this.gameObject.transform.parent.GetComponent<BoxCollider2D>().isTrigger = false;
            }

        }
    }
}
