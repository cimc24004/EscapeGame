using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GardObjectColliderScript : MonoBehaviour
{
    AttackColliderEvent attack_colider_event;
    PlayerSwordManControllerScript player_controller_script;
    PlayerStatus player_status;
    GameObject Parent;
    public bool GardCollider;
    GameObject Boss;
    // Start is called before the first frame update
    void Start()
    {
        player_controller_script = GameObject.FindWithTag("Player").GetComponent<PlayerSwordManControllerScript>();
        player_status = GameObject.FindWithTag("Player").GetComponent<PlayerStatus>();
        Parent = this.transform.parent.gameObject;
        SceneManager.sceneLoaded += SceneLoaded;
        this.gameObject.SetActive(false);
        Boss = GameObject.FindWithTag("Boss");;
    }

    // Update is called once per frame
    void Update()
    {
        if(player_status == null){
            player_status = GameObject.FindWithTag("Player").GetComponent<PlayerStatus>();
        }
        if(GardCollider){
            player_status.GardAttacked(player_status.transform.localScale.x * -1, attack_colider_event.KnockPower);
        }
    }

    void SceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (GameObject.FindWithTag("BossController") != null)
        {
        }
    }
    // private void OnCollisionStay2D(Collision2D collision)
    // {
    //     if (collision.gameObject.tag == "AttackColliderObject")
    //     {
    //         if (player_status != null)
    //         {
    //             // boss_get.BossGet.gameObject.GetComponent<BossStatusSimilarPlayer>().GardAttacked();
    //             player_status.BlockDefenseHere = true;
    //             GardCollider = true;
    //             Boss.GetComponent<BossStatusSimilarPlayer>().GardAttacked();

    //         }
    //     }

    // }

    // private void OnCollisionExit2D(Collision2D collision)
    // {
    //     if (collision.gameObject.tag == "AttackColliderObject")
    //     {
    //         GardCollider = false;

    //     }
    //     if (collision.gameObject.tag == "Bullet")
    //     {
    //         GardCollider = false;
    //     }
    // }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Bullet")
        {
            BulletScript bullet_script = collision.gameObject.GetComponent<BulletScript>();
            if(player_status != null)
            {
                player_status.BlockDefenseHere = true;
                player_status.GardAttacked(bullet_script.x, bullet_script.KnockPower);
                Destroy(collision.gameObject);
                GardCollider = true;
                player_status.BlockDefenseHere = false;
            }
        }

        if (collision.gameObject.tag == "AttackColliderObject")
        {

            attack_colider_event = collision.gameObject.GetComponent<AttackColliderEvent>();
            Debug.Log(collision.gameObject.name);
            Debug.Log(attack_colider_event);
            if(attack_colider_event.parent_tag == "Boss" || attack_colider_event.parent_tag == "Enemy")
            {
                //敵類の攻撃だった場合
                if (player_status != null)
                {
                    // player_status.BlockDefenseHere = true;
                    GardCollider = true;
                    Debug.Log("ガードをしているかつ、攻撃を受けました From GardObjectColliderScript　始まりはここから-------STARTTTTTTTTTTTTTTTTTT");
                }


            }
            if (attack_colider_event.parent_tag == "Player")
            {
                //プレイヤーからの攻撃だった場合
                GardCollider = true;
                BossStatusSimilarPlayer boss_status_similar_player = Boss.GetComponent<BossStatusSimilarPlayer>();
                if(boss_status_similar_player != null){
                    boss_status_similar_player.GardAttacked(attack_colider_event.KnockPower);
                }
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            GardCollider = false;
        }
        if(collision.gameObject.tag == "Boss")
        {
            GardCollider = false;
        }
        if (collision.gameObject.tag == "AttackColliderObject")
        {
            GardCollider = false;

        }
        if (collision.gameObject.tag == "Bullet")
        {
            GardCollider = false;
        }
    }


}
