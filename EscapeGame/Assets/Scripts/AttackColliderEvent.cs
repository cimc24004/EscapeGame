using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
public class AttackColliderEvent : MonoBehaviour
{

    [SerializeField]
    public enum AttackToOr
    {
        Enemy,
        Player,
        Boss
    }
    public enum MineStatus
    {
        Player,
        Enemy,
        Object,
        Boss
    }

    public UnityEvent OnHittingFunction;
    public AttackToOr Attackto_or;
    public MineStatus mine_status;
    public string parent_tag;

    public Vector2 KnockPower;

    public float Attack;

    public bool StartHideMe = false;
    GameObject BossController;

    BoxCollider2D boxCollider;
    PlayerSwordManControllerScript PlayerControllerScript;
    PlayerGunManControllerScript PlayerGunManControllerScript;

    EnemyBossSimilarPlayerControllerScript EnemyBossSimilarPlayerControllerScript;
    PlayerStatus player_status;
    PlayerStatusGunMan player_status_gun_man;

    EnemyStatus enemy_status;

    FriendStatus friend_status;

    BossStatus boss_status;

    GameControllerScript game_controller_script;

    public GameObject ExplosionObject;
    public GameObject EnemyObject;

    public AttackColliderGetScript attack_collider_get_script;
    GameObject Player;
    GameObject GameController;

    public bool CollisionStayMode = false;

    public bool AwakingMode;

    GameObject ParentGameObject;

    public GameObject MyParent;

    CameraShakeScript camera_shake_script;
    private Vector3 ParentLocalScale;
    // Start is called before the first frame update
    void Start()
    {

        if(Camera.main != null){
            camera_shake_script = Camera.main.GetComponent<CameraShakeScript>();
        }
        GameController = GameObject.FindWithTag("GameController");

        game_controller_script = GameController.GetComponent<GameControllerScript>();
        Player = GameObject.FindWithTag("Player");
        if(MyParent != null){
            parent_tag = MyParent.tag;
            ParentGameObject = MyParent.gameObject;
        }


        if(ParentGameObject != null){
            attack_collider_get_script = ParentGameObject.GetComponent<AttackColliderGetScript>();
        }
        if(game_controller_script.player_now_skin == GameControllerScript.PlayerNowSkin.SwordMan)
        {
            PlayerControllerScript = Player.GetComponent<PlayerSwordManControllerScript>();
        }else if(game_controller_script.player_now_skin == GameControllerScript.PlayerNowSkin.GunMan)
        {
            PlayerGunManControllerScript = Player.GetComponent<PlayerGunManControllerScript>();
        }
        if (AttackToOr.Boss == Attackto_or || AttackToOr.Enemy == Attackto_or)
        {
            if(mine_status == MineStatus.Player)
            {
                // this.gameObject.SetActive(false);
                player_status = Player.GetComponent<PlayerStatus>();
                player_status_gun_man = Player.GetComponent<PlayerStatusGunMan>();
            }
        }else if(AttackToOr.Player == Attackto_or)
        {


        }
        if(StartHideMe){
            this.gameObject.SetActive(false);
        }
        if(MineStatus.Object == mine_status){

        }
        if(attack_collider_get_script == null){
            Debug.Log("AttackColliderGetNone: " + this.gameObject.name);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(MyParent != null){
            ParentLocalScale = MyParent.transform.localScale;
        }
        if (PlayerControllerScript == null && player_status == null && PlayerGunManControllerScript == null && player_status_gun_man == null)
        {
            Player = GameObject.FindWithTag("Player");
            player_status = Player.GetComponent<PlayerStatus>();
            player_status_gun_man = Player.GetComponent<PlayerStatusGunMan>();
            PlayerControllerScript = Player.GetComponent<PlayerSwordManControllerScript>();
            PlayerGunManControllerScript = Player.GetComponent<PlayerGunManControllerScript>();

        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log($"AttackColliderさんが{collision.gameObject.name}に当たった");
        if(!CollisionStayMode){
            if(collision.gameObject.tag == "Enemy" || collision.gameObject.tag == "Boss" || collision.gameObject.tag == "Player" || collision.gameObject.tag == "Friend" || collision.gameObject.tag == "Boss"){
                if(attack_collider_get_script != null){
                    attack_collider_get_script.AttackColliderMode = true;
                }
            }
            
            if (mine_status == MineStatus.Player)
            {
                if (collision.CompareTag("Enemy"))
                {
                    enemy_status = collision.gameObject.GetComponent<EnemyStatus>();
                    if (enemy_status != null)
                    {
                        OnHittingFunction.Invoke();
                        ChaseToPlayer chase_to_player = collision.gameObject.GetComponent<ChaseToPlayer>();
                        if(chase_to_player != null){
                            chase_to_player.WalkMode = false;
                        }

                        AttackedPermitTimeChange(0, ref enemy_status.AttackedPermitTime, enemy_status.AttackedPermitTimeInit);
                        enemy_status.Attacked(Attack, KnockPower);
                    }
                }
                if (collision.CompareTag("Boss"))
                {
                    OnHittingFunction.Invoke();
                    boss_status = collision.gameObject.GetComponent<BossStatus>();
                    AttackedPermitTimeChange(0, ref boss_status.AttackedPermitTime, boss_status.AttackedPermitTimeInit);
                    Debug.Log("BOSSにAttackCollider当たった。");
                    boss_status.Attacked(Attack);
                }
            }
            if (mine_status == MineStatus.Boss)
            {
                // BossĚUII
                if (collision.CompareTag("Player"))
                {
                    OnHittingFunction.Invoke();
                    // SimilarBossPlayerĚU
                    PlayerStatus player_status = collision.gameObject.GetComponent<PlayerStatus>();
                    
                    PlayerStatusGunMan player_status_gun_man = collision.gameObject.GetComponent<PlayerStatusGunMan>();
                    if(player_status != null)
                    {
                        if (!player_status.BlockDefenseHere)
                        {
                            player_status.Attacked(Attack, KnockPower);

                        }

                        player_status.BlockDefenseHere = false;



                    }else if(player_status_gun_man != null){                        
                        player_status_gun_man.Attacked(Attack, KnockPower);
                    }

                }else if(collision.CompareTag("Friend")){
                    OnHittingFunction.Invoke();
                    FriendStatus friend_status = collision.gameObject.GetComponent<FriendStatus>();
                    if(friend_status != null){
                        friend_status.Attacked(Attack, KnockPower);
                    }
                }
            }
            if (mine_status == MineStatus.Enemy)
            {
                if (EnemyObject != null && Attackto_or == AttackToOr.Player && !CollisionStayMode)
                {
                    OnHittingFunction.Invoke();
                    if (collision.gameObject.CompareTag("Player"))
                    {
                        enemy_status = EnemyObject.GetComponent<EnemyStatus>();
                        //EnemyĚU
                        PlayerStatus player_status = collision.gameObject.GetComponent<PlayerStatus>();
                        player_status_gun_man = collision.gameObject.GetComponent<PlayerStatusGunMan>();
                        if(player_status != null)
                        {
                            if (!player_status.BlockDefenseHere)
                            {
                                player_status.Attacked(Attack, KnockPower);
                            }
                        }else if(player_status_gun_man != null)
                        {
                            player_status_gun_man.Attacked(Attack, KnockPower);
                        }

                    }else if(collision.CompareTag("Friend")){
                        FriendStatus friend_status = collision.gameObject.GetComponent<FriendStatus>();
                        if(friend_status != null){
                            friend_status.Attacked(Attack, KnockPower);
                        }
                    }
                }
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if(mine_status == MineStatus.Object && CollisionStayMode){
            OnHittingFunction.Invoke();
            PlayerStatus player_status = collision.gameObject.GetComponent<PlayerStatus>();
            EnemyStatus enemy_status = collision.gameObject.GetComponent<EnemyStatus>();
            if(player_status != null)
            {
                player_status.Attacked(Attack, Vector2.zero);
            }
            if(enemy_status != null)
            {
                enemy_status.Attacked(Attack, Vector2.zero);
            }
        }
        if (mine_status == MineStatus.Enemy)
        {
            if (EnemyObject != null && Attackto_or == AttackToOr.Player && CollisionStayMode)
            {
                if(collision.gameObject.tag == "Enemy" || collision.gameObject.tag == "Boss" || collision.gameObject.tag == "Player" || collision.gameObject.tag == "Friend" || attack_collider_get_script.gameObject.tag == "Boss"){
                    if(attack_collider_get_script != null){
                        attack_collider_get_script.AttackColliderMode = true;
                    }
                }
                if (collision.gameObject.CompareTag("Player"))
                {
                    OnHittingFunction.Invoke();
                    enemy_status = EnemyObject.GetComponent<EnemyStatus>();
                    attack_collider_get_script.AttackColliderMode = true;
                    //EnemyĚU
                    PlayerStatus player_status = collision.gameObject.GetComponent<PlayerStatus>();
                    player_status_gun_man = collision.gameObject.GetComponent<PlayerStatusGunMan>();
                    if(player_status != null)
                    {
                        if (!player_status.BlockDefenseHere)
                        {
                            player_status.Attacked(Attack, KnockPower);
                        }
                    }else if(player_status_gun_man != null)
                    {
                        player_status_gun_man.Attacked(Attack, KnockPower);
                    }

                }else if(collision.CompareTag("Friend")){
                    OnHittingFunction.Invoke();
                    FriendStatus friend_status = collision.gameObject.GetComponent<FriendStatus>();
                    if(friend_status != null){
                        friend_status.Attacked(Attack, KnockPower);
                    }
                }
            }
        }
        if (mine_status == MineStatus.Player && CollisionStayMode)
        {
            if (collision.CompareTag("Enemy"))
            {
                OnHittingFunction.Invoke();
                // StartCoroutine(camera_shake_script.Shake(0.1f, 0.1f));
                enemy_status = collision.gameObject.GetComponent<EnemyStatus>();
                if (enemy_status != null)
                {
                    // collision.gameObject.GetComponent<AudioSource>().Play();
                    ChaseToPlayer chase_to_player = collision.gameObject.GetComponent<ChaseToPlayer>();
                    if(chase_to_player != null){
                        chase_to_player.WalkMode = false;
                    }

                    AttackedPermitTimeChange(0, ref enemy_status.AttackedPermitTime, enemy_status.AttackedPermitTimeInit);
                    enemy_status.Attacked(Attack, KnockPower);
                }
            }
            if (collision.CompareTag("Boss"))
            {
                OnHittingFunction.Invoke();
                boss_status = collision.gameObject.GetComponent<BossStatus>();
                AttackedPermitTimeChange(0, ref boss_status.AttackedPermitTime, boss_status.AttackedPermitTimeInit);
                
                boss_status.Attacked(Attack);

            }
        }
        if (mine_status == MineStatus.Boss && CollisionStayMode)
        {
            // BossĚUII
            if (collision.CompareTag("Player"))
            {
                OnHittingFunction.Invoke();
                PlayerStatus player_status = collision.gameObject.GetComponent<PlayerStatus>();
                
                PlayerStatusGunMan player_status_gun_man = collision.gameObject.GetComponent<PlayerStatusGunMan>();
                if(player_status != null)
                {
                    if (!player_status.BlockDefenseHere)
                    {
                        player_status.Attacked(Attack, KnockPower);

                    }

                    player_status.BlockDefenseHere = false;



                }else if(player_status_gun_man != null){
                    player_status_gun_man.Attacked(Attack, KnockPower);
                }
            }else if(collision.CompareTag("Friend")){
                OnHittingFunction.Invoke();
                FriendStatus friend_status = collision.gameObject.GetComponent<FriendStatus>();
                if(friend_status != null){
                    friend_status.Attacked(Attack, KnockPower);
                }
            }
        }

    }
    // private void OnTriggerExit2D(Collider2D other) {
    //     if(other.gameObject.tag == "Enemy" || other.gameObject.tag == "Boss" || other.gameObject.tag == "Player" || other.gameObject.tag == "Friend"){
    //         attack_collider_get_script.AttackColliderMode = false;
    //     }
    // }

    void AttackedPermitTimeChange(float time, ref float AttackedPermitTime, float InitAttackedPermitTime){
        if(AwakingMode){
            AttackedPermitTime = time;
        }else{
            AttackedPermitTime = InitAttackedPermitTime;
        }
    }

}
