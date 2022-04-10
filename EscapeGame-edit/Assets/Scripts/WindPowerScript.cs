using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class WindPowerScript : MonoBehaviour
{
    Rigidbody2D rigid;
    public float speed;
    public float Vector;
    public float AttackPower;

    public float DestroyMine;

    float time;

    AreaEffector2D area_effector;
    GameObject MainCamera;
    CameraShakeScript camera_shake_script;

    public UnityEvent unity_event;

    private float target_mass;
    private float target_gravity_scale;

    public AttackColliderEvent attack_collider;
    private void Start()
    {
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        MainCamera = GameObject.FindWithTag("MainCamera");
        if(MainCamera != null)
        {
            camera_shake_script = MainCamera.GetComponent<CameraShakeScript>();
            // if (!camera_shake_script.ShakingNow)
            // {
                // StartCoroutine(camera_shake_script.Shake(1, 0.3f));
                // camera_shake_script.duration = 1;
                camera_shake_script.magnitude = 1;
                camera_shake_script.duration = 1;
                camera_shake_script.Shaking = true;
            // }
        }
        StartCoroutine(DestroyMineWaitTime());
    }
    private void Update()
    {
    }
    private void FixedUpdate()
    {
        rigid.AddForce(new Vector2(speed * Vector, 0));

        if(DestroyMine < time)
        {
            Destroy(this.gameObject);
        }
    }

    public void SpeedAndVectorAttackSet(float speed, float Vector, float AttackPower)
    {
        this.speed = speed;
        this.Vector = Vector;
        this.AttackPower = AttackPower;
        area_effector = this.gameObject.GetComponent<AreaEffector2D>();
        if(area_effector != null)
        {
            area_effector.forceAngle = Vector * area_effector.forceAngle;
            area_effector.forceMagnitude = Vector * area_effector.forceMagnitude;
        }
        attack_collider.Attack = AttackPower;
    }

    IEnumerator DestroyMineWaitTime()
    {
        yield return new WaitForSeconds(DestroyMine);
        Destroy(this.gameObject);
    }
    // private void OnCollisionStay2D(Collision2D collision)
    // {
    //     Debug.Log(collision.gameObject.name);
    // }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Wall")
        {
            Destroy(this.gameObject);
        }

    }
    private void OnTriggerExit2D(Collider2D collision)
    {
    }
}
