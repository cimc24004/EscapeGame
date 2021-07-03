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

    Vector2 Forwards;
    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        Player = GameObject.FindWithTag("Player");
        rigid = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        GroundMode = this.gameObject.transform.Find("GroundCheck").gameObject.GetComponent<GroundCheckScript>().Ground;
        if (!WalkMode)
        {
            StartCoroutine(WalkModeTrue());
        }
        if(Player.transform.position.x - this.transform.position.x < 0)
        {
            this.transform.localScale = new Vector3(1, this.transform.localScale.y, 1);
        }else if(Player.transform.position.x - this.transform.position.x > 0)
        {

            this.transform.localScale = new Vector3(-1, this.transform.localScale.y, 1);
        }
        if(Player.transform.position.x - this.transform.position.x > 0)
        {
            Forwards = new Vector2(1 * speed, 0);
        }
        else if(Player.transform.position.x - this.transform.position.x < 0)
        {
            Forwards = new Vector2(-1 * speed, 0);

        }
        if(WalkMode && GroundMode)
        {
            rigid.velocity = Forwards;

            anim.SetBool("Walk", WalkMode);
        }
    }
    private IEnumerator WalkModeTrue()
    {
        yield return new WaitForSeconds(1f);
        WalkMode = true;
    }

}
