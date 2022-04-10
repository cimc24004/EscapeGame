using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChaseToGunBossCameraScript : MonoBehaviour
{
    public float ChaseSpeed;
    public GameObject Target;
    public bool ChaseMode;

    // Start is called before the first frame update
    void Start()
    {
       
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (ChaseMode)
        {
            
            Vector3 Target_transform = new Vector3(Target.transform.position.x, this.transform.position.y, this.transform.position.z);
            this.transform.position = Vector3.Lerp(this.transform.position, Target_transform, ChaseSpeed);
        }
        else
        {
            this.gameObject.SetActive(false);
        }

    }
}
