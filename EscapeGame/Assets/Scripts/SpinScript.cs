using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
public class SpinScript : SerializedMonoBehaviour
{
    public enum SpinRotation{
        X,
        Y,
        Z
    };
    public bool StartSpin = true;

    public SpinRotation spin_rotation;

    public bool TargetRotationPoint;
    
    [ShowIf("TargetRotationPoint")]
    public float TargetRotation;
    
    public bool FullCircle;
    
    public float speed;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        // Spin();
        SpinRotationGO(spin_rotation);
    }

    public void Spin(){
        SpinRotationGO(spin_rotation);
    }

    public void SpinRotationGO(SpinRotation spin_rotation){
        if(TargetRotationPoint){
            // transform.rotation = Quaternion.Euler();
        }
        if(FullCircle){
            if(spin_rotation == SpinRotation.Z){
                // transform.rotation = Quaternion.Euler(this.transform.rotation.x,this.transform.rotation.y,360);
                transform.Rotate(new Vector3(0, 0, speed));
            }else if(spin_rotation == SpinRotation.X){
                transform.Rotate(new Vector3(speed, 0, 0));
            }else if(spin_rotation == SpinRotation.Y){
                transform.Rotate(new Vector3(0, speed, 0));
            }

        }
    }
    
}
