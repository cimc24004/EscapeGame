using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
    private void Start()
    {
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        MainCamera = Camera.main.gameObject;
        camera_shake_script = MainCamera.GetComponent<CameraShakeScript>();
        if (!camera_shake_script.ShakingNow)
        {
            StartCoroutine(camera_shake_script.Shake(1, 0.3f));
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
    }

    IEnumerator DestroyMineWaitTime()
    {
        yield return new WaitForSeconds(DestroyMine);
        Destroy(this.gameObject);
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        Debug.Log(collision.gameObject.name);
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        Debug.Log(collision.gameObject.name);
        Rigidbody2D rigid_collision_target = collision.gameObject.GetComponent<Rigidbody2D>();
        if(rigid_collision_target != null)
        {
            rigid_collision_target.velocity = Vector2.zero;
            time += Time.deltaTime;
        }
        if(collision.gameObject.tag == "Enemy")
        {
            EnemyStatus enemy_status = collision.gameObject.GetComponent<EnemyStatus>();
            if(enemy_status != null)
            {
                enemy_status.Attacked(AttackPower);
            }
        }
        if(collision.gameObject.tag == "Wall")
        {
            Destroy(this.gameObject);
        }
        if (collision.gameObject.tag == "Boss")
        {
            BossStatusSimilarPlayer boss_stauts_similar_player = collision.gameObject.GetComponent<BossStatusSimilarPlayer>();
            GunBossStatusScript gun_boss_stauts = collision.gameObject.GetComponent<GunBossStatusScript>();
            //Debug.Log("HElloBOSSSSSSSSSSSSSS");
            //Debug.Log(collision.gameObject.name);

            if(boss_stauts_similar_player != null)
            {
                boss_stauts_similar_player.Attacked(AttackPower);
            }else if (gun_boss_stauts != null)
            {
                gun_boss_stauts.Attacked(AttackPower);
            }
        }
    }
}
