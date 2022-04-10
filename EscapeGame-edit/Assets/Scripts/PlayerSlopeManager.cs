using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSlopeManager : MonoBehaviour
{
    public LayerMask ground_mask;
    public float slopeCheckDistance;
    public float PermitSlopeAngle = 90;
    public bool IsOnSlope;
    public bool IsOnWall;
    public float SlopeSideAngle;
    public float slopeDownAngle;
    public Vector2 slopeNormalPerp;
    public GroundCheckScript ground_check_script;
    public PhysicsMaterial2D noFriction;
    public PhysicsMaterial2D FullFriction;
    private Vector2 colliderSize;
    private Rigidbody2D rigid;
    private PlayerProMove player_move_script;

    private bool IsGrounded;
    private float SlopeDownAngleOld;
    private CapsuleCollider2D my_collider;
    private StairsIntoPlayerScript stairs_into_player_script;
    private float x;
    private float y;

    private bool StairCol;
    // Start is called before the first frame update
    void Start()
    {
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        player_move_script = this.gameObject.GetComponent<PlayerProMove>();
        // ground_check_script = player_move_script.ground_check_script;
        my_collider = this.gameObject.GetComponent<CapsuleCollider2D>();
        colliderSize = my_collider.size;
    }

    // Update is called once per frame
    void Update()
    {
        x = Input.GetAxis("Horizontal");
        y = Input.GetAxis("Vertical");
        IsGrounded = ground_check_script.Ground;
        ground_check_script.IsOnWall = this.IsOnWall;
    }
    void FixedUpdate()
    {
        SlopeCheck();
        // if(IsGrounded && !IsOnSlope){
        //     //普通の平坦な道
        //     rigid.velocity = new Vector2(speed * x, 0);
        
        // }else if(IsGrounded && IsOnSlope){
        //     //坂道にいる場合
        //     rigid.velocity = new Vector2(speed * slopeNormalPerp.x *  x, speed * slopeNormalPerp.y * x);

        // }else if(!IsGrounded){
        //     //空中にいる場合
        //     rigid.velocity = new Vector2(speed * x, rigid.velocity.y);

        // }
        if(!IsOnSlope){
            IsOnWall = false;
        }
    }

    private void SlopeCheck(){
        Vector2 checkPos = transform.position - new Vector3(0.0f, colliderSize.y / 2);
        SlopeCheckHorizontal(checkPos);
        SlopeCheckVertical(checkPos);
    }
    private void SlopeCheckHorizontal(Vector2 _checkPos){
        RaycastHit2D slopeHitfront = Physics2D.Raycast(_checkPos, transform.right, slopeCheckDistance, ground_mask);
        RaycastHit2D slopeHitBack = Physics2D.Raycast(_checkPos, -transform.right, slopeCheckDistance, ground_mask);
        if(slopeHitfront){
            IsOnSlope = true;
            SlopeSideAngle = Vector2.Angle(slopeHitfront.normal, Vector2.up);
            Debug.DrawRay(slopeHitfront.point, slopeHitfront.normal, Color.blue);
        }else if(slopeHitBack){
            IsOnSlope = true;
            SlopeSideAngle = Vector2.Angle(slopeHitBack.normal, Vector2.up);
            Debug.DrawRay(slopeHitBack.point, slopeHitBack.normal, Color.yellow);
        }else{
            SlopeSideAngle = 0.0f;
            IsOnSlope = false;
        }
    }
    private void SlopeCheckVertical(Vector2 _checkPos){
        RaycastHit2D hit = Physics2D.Raycast(_checkPos, Vector2.down, slopeCheckDistance, ground_mask);
        if(hit){
            slopeNormalPerp = Vector2.Perpendicular(hit.normal).normalized;
            slopeDownAngle = Vector2.Angle(hit.normal, Vector2.up);

            if(slopeDownAngle != SlopeDownAngleOld){
                IsOnSlope = true;
            }
            if(IsOnSlope){
                if(slopeDownAngle > 85 || SlopeSideAngle > 85){
                    IsOnWall = true;
                }else{
                    IsOnWall = false;
                }
            }
            SlopeDownAngleOld = slopeDownAngle;
            //水平線
            Debug.DrawRay(hit.point, slopeNormalPerp, Color.red);
            //垂直
            Debug.DrawRay(hit.point, hit.normal, Color.green);

        }
        if(IsOnSlope && x == 0.0f && PermitSlopeAngle > slopeDownAngle && PermitSlopeAngle > SlopeSideAngle){
            rigid.sharedMaterial = FullFriction;
        }else{
            if(IsGrounded){
                rigid.sharedMaterial = null;
            }
        }
    }
}
