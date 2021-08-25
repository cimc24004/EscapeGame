using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageControllerScript : MonoBehaviour
{
    public bool MoveCamera = true;
    BackgroundCameraMovement background_camera_movement;
    // Start is called before the first frame update
    void Start()
    {
        background_camera_movement = GameObject.FindWithTag("GameController").GetComponent<GameControllerScript>().BackGroundCamera.GetComponent<BackgroundCameraMovement>();
        background_camera_movement.MovingPermit = MoveCamera;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
