using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundImagesMovement : MonoBehaviour
{
    public static BackgroundImagesMovement background_image;
    // Start is called before the first frame update
    void Start()
    {
    }
    private void Awake() {
        background_image = this;
    }
    public void BackGroundImagesMovement()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
