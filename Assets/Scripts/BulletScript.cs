using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletScript : MonoBehaviour
{
    public float speed;
    float PlayerToEnemy;
    public float x;
    bool go;
    Rigidbody2D rigid;
    PlayerStatus player_status;
    BossControllerOfBossGet boss_get_script;
    GunBossStatusScript gun_boss_status;
    // Start is called before the first frame update
    void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
         player_status = GameObject.FindWithTag("Player").gameObject.GetComponent<PlayerStatus>();
        boss_get_script = GameObject.FindWithTag("BossController").GetComponent<BossControllerOfBossGet>();
        gun_boss_status = boss_get_script.BossGet.GetComponent<GunBossStatusScript>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (go)
        {
            rigid.velocity = Vector2.right * x * speed * Time.deltaTime;
            if(this.transform.position.x > 1000 || this.transform.position.x < -1000 )
            {
                Destroy(this.gameObject);
            }
        }
    }
    
    public void DirectionAndSpeedSet(float x, float speed)
    {
        this.x = x;
        this.speed = speed;
        go = true;

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        player_status = GameObject.FindWithTag("Player").gameObject.GetComponent<PlayerStatus>();
        //Debug.Log(collision.gameObject);
        if (collision.gameObject.tag == "GardObject")
        {
            player_status.BlockDefenseHere = true;
            player_status.GardAttacked(x);
            Destroy(gameObject);
        }
        if (collision.gameObject.tag == "Player")
        {
            //player_status.BlockDefenseHere = false;
            if (player_status.BlockDefenseHere == false)
            {
                player_status.Attacked(gun_boss_status.Attack_fire, Vector2.zero);
            }
            player_status.BlockDefenseHere = false;
            Destroy(this.gameObject);
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

    }
    private void OnCollisionTrigger2D(Collision2D collision)
    {

    }
}
