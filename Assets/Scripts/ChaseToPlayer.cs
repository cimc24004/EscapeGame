using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChaseToPlayer : MonoBehaviour
{
    Animator anim;
    GameObject Player;
    public float speed;
    private float rad;
    private Vector2 Position;
    Rigidbody2D rigid;
    public bool WalkMode;
    public bool GroundMode;
    public bool PermitAnimationMove = true;
    Vector2 Forwards;

    GameObject GroundCheck;
    GroundCheckScript ground_check_script;

    EnemyAnimationChange enemy_animation_change;
    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        Player = GameObject.FindWithTag("Player");
        rigid = GetComponent<Rigidbody2D>();
        GroundCheck = this.gameObject.transform.Find("GroundCheck").gameObject;
        if(GroundCheck == null)
        {
            Debug.LogError("GroundCheckÇ™å©Ç¬Ç©ÇËÇ‹ÇπÇÒÇ≈ÇµÇΩÅB" + this.gameObject.name);
        }
        ground_check_script = GroundCheck.GetComponent<GroundCheckScript>();
        enemy_animation_change = this.gameObject.GetComponent<EnemyAnimationChange>();
    }

    // Update is called once per frame
    void Update()
    {
        GroundMode = ground_check_script.Ground;
        if (!WalkMode)
        {
            StartCoroutine(WalkModeTrue());
        }
        if(Vector2.Distance(Player.transform.position, this.transform.position) <= 5 && Vector2.Distance(Player.transform.position, this.transform.position) >= 1)
        {
            PermitAnimationMove = true;
            Debug.Log(Player.transform.position.y - this.transform.position.y + this.name);
            if (Mathf.Abs(Player.transform.position.y - this.transform.position.y) >= 0.1 && Mathf.Abs(Player.transform.position.y - this.transform.position.y) <= 2)
            {
                Debug.Log("ìÆÇØÇÈÇÕÇ∏âF");
                if (Player.transform.position.x - this.transform.position.x < 0)
                {
                    this.transform.localScale = new Vector3(1, this.transform.localScale.y, 1);
                }
                else if (Player.transform.position.x - this.transform.position.x > 0)
                {

                    this.transform.localScale = new Vector3(-1, this.transform.localScale.y, 1);
                }
                if (Player.transform.position.x - this.transform.position.x > 0)
                {
                    Forwards = new Vector2(1 * speed, 0);
                }
                else if (Player.transform.position.x - this.transform.position.x < 0)
                {
                    Forwards = new Vector2(-1 * speed, 0);

                }

            }

        }
        else
        {
            PermitAnimationMove = false;
        }
        if (WalkMode && GroundMode && PermitAnimationMove)
        {
            rigid.velocity = Forwards;
            if(enemy_animation_change == null)
            {
                anim.SetBool("Walk", WalkMode);
            }
        }
    }
    private IEnumerator WalkModeTrue()
    {
        yield return new WaitForSeconds(1f);
        WalkMode = true;
    }

}
