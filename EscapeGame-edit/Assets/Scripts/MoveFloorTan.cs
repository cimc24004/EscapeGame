using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveFloorTan : MonoBehaviour
{
    public Vector2 MoveTanspeed;
    public Vector2 MoveTanMax;
    public Vector2 MoveTanMin;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(this.transform.position.x > MoveTanMax.x && this.transform.position.y > MoveTanMax.y)
        {
            this.transform.Translate(MoveTanspeed * 0.01f);
        }
        else if(this.transform.position.x < MoveTanMin.x && this.transform.position.y < MoveTanMin.y)
        {
            this.transform.Translate(MoveTanspeed * -0.01f);
        }
    }

    
}
