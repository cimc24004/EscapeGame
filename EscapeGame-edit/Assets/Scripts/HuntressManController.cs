using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class HuntressManController : MonoBehaviour
{
    private Rigidbody2D rigid;
    private Animator anim;
    public bool JumpBack = false;
    public float JumpPower = 3;
    private Vector2 DefaultPosition;
    public float TargetJumpToPositionX;
    private int PlayerToMine;
    private GameObject Player;
    private float DefaultGravityScale;
    private bool JumpNow = false;
    public GroundCheckScript ground_check_script;
    private EnemyMove enemy_move;
    private EnemyAttackColliderOnScript enemy_attack_collider_script;
    private float TimeNowFromJump;
    private Tween tween;
    // Start is called before the first frame update
    void Start()
    {
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        DefaultPosition = this.gameObject.transform.position;
        Player = GameObject.FindWithTag("Player");
        anim = this.gameObject.GetComponent<Animator>();
        enemy_move = this.gameObject.GetComponent<EnemyMove>();
        enemy_attack_collider_script = this.gameObject.GetComponent<EnemyAttackColliderOnScript>();
        DefaultGravityScale = rigid.gravityScale;
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.transform.position.x - this.transform.position.x > 0)
        {
            PlayerToMine = 1;
        }else if(Player.transform.position.x - this.transform.position.x < 0)
        {
            PlayerToMine = -1;
        }
        if (JumpBack)
        {
            anim.SetTrigger("Jump");
            rigid.gravityScale = 0;
            enemy_move.enabled = false;
            enemy_attack_collider_script.enabled = false;
            tween = rigid.DOJump(new Vector2(this.transform.position.x - TargetJumpToPositionX * PlayerToMine, DefaultPosition.y), JumpPower, 0, 1).SetEase(Ease.Linear).SetLink(this.gameObject).OnComplete(() =>
            {
                Debug.Log("コンプリート");
                JumpReset();
            });
            JumpBack = false;
            JumpNow = true;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        tween.Kill();
        if (JumpNow)
        {
            JumpReset();
        }
    }
    private void JumpReset()
    {
        enemy_move.enabled = true;
        enemy_attack_collider_script.enabled = true;
        rigid.gravityScale = DefaultGravityScale;
        anim.SetTrigger("LongAttack");
        JumpNow = false;
        TimeNowFromJump = 0;
    }
    public void JumpToTrue()
    {
        int Random = UnityEngine.Random.Range(0, 2);
        if(Random == 1)
        {
            JumpBack = true;
        }
    }
}
