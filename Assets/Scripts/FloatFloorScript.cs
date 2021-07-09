using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloatFloorScript : MonoBehaviour
{
    GroundCheckScript ground_check_script;
    public bool PlayerDown;
    PlatformEffector2D plat_form_effector2d;
    public float DefaultSurFaceArc = 0;
    bool Collision;
    // Start is called before the first frame update
    void Start()
    {
        plat_form_effector2d = this.gameObject.GetComponent<PlatformEffector2D>();
        DefaultSurFaceArc = plat_form_effector2d.surfaceArc;
    }

    // Update is called once per frame
    void Update()
    {
    }

    private void OnTriggerStay2D(Collider2D collision)
    {

    }

}
