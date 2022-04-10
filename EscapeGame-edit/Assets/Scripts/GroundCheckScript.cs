using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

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
    public GameObject MoveFloor;
    public ParentNullOrParentExits parent_null_or;
    public bool PermitParentMode = true;
    public GameObject DefaultParentGame;
    public bool UsingPhysics = false;
    public bool IsOnWall = false;
    // Start is called before the first frame update
    void Start()
    {
        //SceneManager.activeSceneChanged += ActiveSceneChanged;
    }

    // Update is called once per frame
    void Update()
    {
        if (!PermitParentMode)
        {
            MoveFloorMode = false;
        }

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


    /*void ActiveSceneChanged(Scene thisScene, Scene nextScene)
    {

        Debug.Log("Loaded!!!!!!!!!!!!!");
        if (DefaultParentGame != null && parent_null_or == ParentNullOrParentExits.ParentExits)
        {
            this.transform.parent.SetParent(DefaultParentGame.transform);
        }
        else if (parent_null_or == ParentNullOrParentExits.ParentNull)
        {
            this.transform.parent.SetParent(null);
        }

    }*/
    private void OnTriggerStay2D(Collider2D collision)
    {
        if(!UsingPhysics){
            if (collision.gameObject.tag == "Ground")
            {
                Ground = true;
                usually_ground = true;
            }
        }

        if (collision.gameObject.tag == "MoveFloor" && PermitParentMode)
        {
            MoveFloor = collision.gameObject;
            Ground = true;
            MoveFloorMode = true;
        }
        if(collision.gameObject.tag == "FloatFloor")
        {
            Ground = true;
            FloatFloorMode = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if(!UsingPhysics){
            if (collision.gameObject.tag == "Ground")
            {
                Ground = false;
                usually_ground = false;
            }
        }
        if (collision.gameObject.tag == "MoveFloor")
        {
            Ground = false;
            MoveFloorMode = false;
        }
        if (collision.gameObject.tag == "FloatFloor")
        {
            Ground = false;
            FloatFloorMode = false;
        }
    }
    private void OnCollisionStay2D(Collision2D collision)
    {

        if(!UsingPhysics){
            if (collision.gameObject.tag == "Ground")
            {
                Ground = true;
                usually_ground = true;
            }
        }
        if (collision.gameObject.tag == "MoveFloor" && PermitParentMode)
        {
            MoveFloor = collision.gameObject;
            Ground = true;
            MoveFloorMode = true;
        }
        if(collision.gameObject.tag == "FloatFloor")
        {
            Ground = true;
            FloatFloorMode = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if(!UsingPhysics){
            if (collision.gameObject.tag == "Ground")
            {
                Ground = false;
                usually_ground = false;
            }
        }
        if (collision.gameObject.tag == "MoveFloor")
        {
            Ground = false;
            MoveFloorMode = false;
        }
        if (collision.gameObject.tag == "FloatFloor")
        {
            Ground = false;
            FloatFloorMode = false;
        }
    }
    public void GroundModeSet(bool _Ground){
        this.Ground = _Ground;
    }
}
