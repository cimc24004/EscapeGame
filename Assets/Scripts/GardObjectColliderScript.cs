using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GardObjectColliderScript : MonoBehaviour
{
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
        
    }

    void SceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (GameObject.FindWithTag("BossController") != null)
        {
        }
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            if (player_status != null)
            {
                GardCollider = true;
                player_status.BlockDefenseHere = true;
                player_status.GardAttacked(collision.gameObject.transform.localScale.x);
            }
        }
        if (collision.gameObject.tag == "Boss")
        {
            if (player_status != null)
            {
                GardCollider = true;
                player_status.BlockDefenseHere = true;    
                player_status.GardAttacked(player_status.gameObject.transform.localScale.x * -1);

            }
        }
        if (collision.gameObject.tag == "AttackColliderObject")
        {
            if (player_status != null)
            {
                // boss_get.BossGet.gameObject.GetComponent<BossStatusSimilarPlayer>().GardAttacked();
                player_status.BlockDefenseHere = true;
                GardCollider = true;
                Boss.GetComponent<BossStatusSimilarPlayer>().GardAttacked();

            }
        }

    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            GardCollider = false;
        }

        if (collision.gameObject.tag == "AttackColliderObject")
        {
            GardCollider = false;

        }
        if (collision.gameObject.tag == "Boss")
        {
            GardCollider = false;
        }
        if (collision.gameObject.tag == "Bullet")
        {
            GardCollider = false;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {

        if (collision.gameObject.tag == "Enemy")
        {
            if (player_status != null)
            {
                GardCollider = true;
                player_status.BlockDefenseHere = true;
                player_status.GardAttacked(collision.gameObject.transform.localScale.x);

            }
        }
        if(collision.gameObject.tag == "Boss")
        {
            if (player_status != null)
            {
                GardCollider = true;
                player_status.BlockDefenseHere = true;
                player_status.GardAttacked(player_status.gameObject.transform.localScale.x * -1);

            }
        }
        if (collision.gameObject.tag == "AttackColliderObject")
        {
            if(collision.gameObject.transform.parent.parent != null)
            {
                if(collision.gameObject.transform.parent.parent.gameObject.tag == "Boss")
                {
                    if (player_status != null)
                    {
                        player_status.BlockDefenseHere = true;
                        GardCollider = true;
                        player_status.GardAttacked(player_status.transform.localScale.x * -1);
                    }


                }
                if (collision.gameObject.transform.parent.parent.gameObject.tag == "Player")
                {
                    /*if (EnemyBossSimilarPlayerControllerScript.SpecialAttackMode)
                    {
                        Instantiate(ExplosionObject, collision.gameObject.transform.position, Quaternion.identity);
                    }*/
                    Boss.GetComponent<BossStatusSimilarPlayer>().GardAttacked();
                    GardCollider = true;
                }
            }

        }


    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Bullet")
        {
            if(player_status != null)
            {
                player_status.BlockDefenseHere = true;
                player_status.GardAttacked(collision.gameObject.GetComponent<BulletScript>().x);
                Destroy(collision.gameObject);
                GardCollider = true;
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
