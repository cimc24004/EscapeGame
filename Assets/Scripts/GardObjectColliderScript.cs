using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GardObjectColliderScript : MonoBehaviour
{
    PlayerControllerScript player_controller_script;
    PlayerStatus player_status;
    GameObject Parent;
    public bool GardCollider;
    // Start is called before the first frame update
    void Start()
    {
        player_controller_script = GameObject.FindWithTag("Player").GetComponent<PlayerControllerScript>();
        player_status = GameObject.FindWithTag("Player").GetComponent<PlayerStatus>();
        Parent = this.transform.parent.gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            player_status.GardAttacked(collision.gameObject.transform.localScale.x);
            GardCollider = true;
        }

        if(collision.gameObject.tag == "AttackColliderObject")
        {
           this.transform.parent.gameObject.gameObject.GetComponent<BossStatusSimilarPlayer>().GardAttacked();

            GardCollider = true;

        }
        if (collision.gameObject.tag == "Bullet")
        {
            GardCollider = true;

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
        if (collision.gameObject.tag == "Bullet")
        {
            GardCollider = false;

        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {

        if (collision.gameObject.tag == "Enemy")
        {
            player_status.GardAttacked(collision.gameObject.transform.localScale.x);
            GardCollider = true;
        }

        if (collision.gameObject.tag == "AttackColliderObject")
        {
            this.transform.parent.gameObject.gameObject.GetComponent<BossStatusSimilarPlayer>().GardAttacked();
            GardCollider = true;

        }
        if (collision.gameObject.tag == "Bullet")
        {
            player_status.GardAttacked(collision.gameObject.transform.localScale.x);
            GardCollider = true;

        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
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
