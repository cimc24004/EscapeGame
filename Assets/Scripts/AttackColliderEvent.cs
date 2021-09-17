using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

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
    public AttackToOr Attackto_or;
    public MineStatus mine_status;
    public Vector2 ColliderOffSet;
    public Vector2 ColliderSize;

    public string parent_tag;

    public Vector2 KnockPower;

    public float Attack;

    public bool StartHideMe = false;
    GameObject BossController;

    BoxCollider2D boxCollider;
    PlayerSwordManControllerScript PlayerControllerScript;
    PlayerGunManControllerScript PlayerGunManControllerScript;

    KingBossControllerScript KingBossController;
    EnemyBossSimilarPlayerControllerScript EnemyBossSimilarPlayerControllerScript;
    PlayerStatus player_status;
    PlayerStatusGunMan player_status_gun_man;

    EnemyStatus enemy_status;

    FriendStatus friend_status;
    BossStatusSimilarPlayer boss_status_player_similar;
    GunBossStatusScript gun_boss_status;

    KingBossStatusScript king_boss_status;

    GameControllerScript game_controller_script;

    public GameObject ExplosionObject;
    public GameObject EnemyObject;

    public AttackColliderGetScript attack_collider_get_script;
    GameObject Player;
    GameObject GameController;

    public bool CollisionStayMode = false;

    GameObject ParentGameObject;

    public GameObject MyParent;

    // Start is called before the first frame update
    void Start()
    {
        boxCollider = this.gameObject.GetComponent<BoxCollider2D>();
        ColliderOffSet = boxCollider.offset;
        ColliderSize = boxCollider.size;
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
                this.gameObject.SetActive(false);
                player_status = Player.GetComponent<PlayerStatus>();
                player_status_gun_man = Player.GetComponent<PlayerStatusGunMan>();
            }
        }else if(AttackToOr.Player == Attackto_or)
        {
            // if(mine_status == MineStatus.Boss)
            // {
            //     EnemyBossSimilarPlayerControllerScript = EnemyBossSimilarPlayerControllerScript.enemy_boss_controller;
            //     if(EnemyBossSimilarPlayerControllerScript != null){
            //         boss_status_player_similar = EnemyBossSimilarPlayerControllerScript.enemy_boss_controller.gameObject.GetComponent<BossStatusSimilarPlayer>();
            //     }
            //     king_boss_status = KingBossStatusScript.king_boss_status;
            //     KingBossController = KingBossStatusScript.king_boss_status.gameObject.GetComponent<KingBossControllerScript>();
                
            //     gun_boss_status = GunBossStatusScript.gun_boss_status;
            // }else if(mine_status == MineStatus.Enemy)
            // {

            // }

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
        if (PlayerControllerScript == null && player_status == null && PlayerGunManControllerScript == null && player_status_gun_man == null)
        {
            Player = GameObject.FindWithTag("Player");
            player_status = Player.GetComponent<PlayerStatus>();
            player_status_gun_man = Player.GetComponent<PlayerStatusGunMan>();
            PlayerControllerScript = Player.GetComponent<PlayerSwordManControllerScript>();
            PlayerGunManControllerScript = Player.GetComponent<PlayerGunManControllerScript>();

            EnemyBossSimilarPlayerControllerScript = EnemyBossSimilarPlayerControllerScript.enemy_boss_controller;
            if (EnemyBossSimilarPlayerControllerScript.enemy_boss_controller != null)
            {
                boss_status_player_similar = EnemyBossSimilarPlayerControllerScript.enemy_boss_controller.gameObject.GetComponent<BossStatusSimilarPlayer>();
            }
            gun_boss_status = GunBossStatusScript.gun_boss_status;
            if(KingBossStatusScript.king_boss_status != null){
                king_boss_status = KingBossStatusScript.king_boss_status;
                KingBossController = KingBossStatusScript.king_boss_status.gameObject.GetComponent<KingBossControllerScript>();
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(!CollisionStayMode){
            if(collision.gameObject.tag == "Enemy" || collision.gameObject.tag == "Boss" || collision.gameObject.tag == "Player" || collision.gameObject.tag == "Friend"){
                if(attack_collider_get_script != null){
                    attack_collider_get_script.AttackColliderMode = true;
                }
            }
            
            if (mine_status == MineStatus.Player)
            {
                KingBossController = collision.gameObject.GetComponent<KingBossControllerScript>();
                EnemyBossSimilarPlayerControllerScript = collision.gameObject.GetComponent<EnemyBossSimilarPlayerControllerScript>();
                boss_status_player_similar = collision.gameObject.GetComponent<BossStatusSimilarPlayer>();
                gun_boss_status = collision.gameObject.GetComponent<GunBossStatusScript>();
                king_boss_status = collision.gameObject.GetComponent<KingBossStatusScript>();
                HitEffectActiveScript hit_effect_active_script = collision.gameObject.GetComponent<HitEffectActiveScript>();
                if(hit_effect_active_script != null){
                    Debug.Log("ActiveOn関数通るはずだよおお");
                    hit_effect_active_script.ActiveOn();
                }

                if (collision.CompareTag("Enemy"))
                {
                    enemy_status = collision.gameObject.GetComponent<EnemyStatus>();
                    if (enemy_status != null)
                    {
                        enemy_status.Damage = true;
                        // collision.gameObject.GetComponent<AudioSource>().Play();
                        ChaseToPlayer chase_to_player = collision.gameObject.GetComponent<ChaseToPlayer>();
                        if(chase_to_player != null){
                            chase_to_player.WalkMode = false;
                        }
                        enemy_status.Attacked(Attack, KnockPower);
                    }
                }
                if (collision.CompareTag("Boss"))
                {
                    //{XŞ_[WđóŻ˝ĆŤB
                    KingBossController = collision.gameObject.GetComponent<KingBossControllerScript>();
                    EnemyBossSimilarPlayerControllerScript = collision.gameObject.GetComponent<EnemyBossSimilarPlayerControllerScript>();
                    boss_status_player_similar = collision.gameObject.GetComponent<BossStatusSimilarPlayer>();
                    gun_boss_status = collision.gameObject.GetComponent<GunBossStatusScript>();
                    king_boss_status = collision.gameObject.GetComponent<KingBossStatusScript>();

                    //GunMan
                    if (gun_boss_status != null)
                    {
                        //BOSSGUNĚXNvgŔs
                        gun_boss_status.Damage = true;

                        gun_boss_status.Attacked(Attack);
                    }
                    //SwordMan
                    if (boss_status_player_similar != null)
                    {
                        boss_status_player_similar.Damage = true;
                        boss_status_player_similar.gameObject.GetComponent<EnemyBossSimilarPlayerMoveScript>().MoveMode = false;
                        boss_status_player_similar.Attacked(Attack);
                    }
                    //King
                    if(king_boss_status != null){
                        king_boss_status.Damage = true;


                        king_boss_status.gameObject.GetComponent<KingBossMoveScript>().MoveMode = false;
                        king_boss_status.Attacked(Attack);
                    }

                }
            }
            if (mine_status == MineStatus.Boss)
            {
                KingBossController = this.gameObject.transform.parent.transform.parent.GetComponent<KingBossControllerScript>();
                EnemyBossSimilarPlayerControllerScript = this.gameObject.transform.parent.transform.parent.GetComponent<EnemyBossSimilarPlayerControllerScript>();
                boss_status_player_similar = this.gameObject.transform.parent.transform.parent.GetComponent<BossStatusSimilarPlayer>();
                gun_boss_status = this.gameObject.transform.parent.transform.parent.GetComponent<GunBossStatusScript>();
                king_boss_status = this.gameObject.transform.parent.transform.parent.GetComponent<KingBossStatusScript>();
                // BossĚUII
                if (collision.CompareTag("Player"))
                {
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
                    Debug.Log("EnemyObject------------------------");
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
        Debug.Log("OnTriggerStay2D---------------------------------");
        if(mine_status == MineStatus.Object && CollisionStayMode){
            PlayerStatus player_status = collision.gameObject.GetComponent<PlayerStatus>();
            player_status.Attacked(Attack, Vector2.zero);
        }
        if (mine_status == MineStatus.Enemy)
        {
            if (EnemyObject != null && Attackto_or == AttackToOr.Player && CollisionStayMode)
            {
                if(collision.gameObject.tag == "Enemy" || collision.gameObject.tag == "Boss" || collision.gameObject.tag == "Player" || collision.gameObject.tag == "Friend"){
                    if(attack_collider_get_script != null){
                        attack_collider_get_script.AttackColliderMode = true;
                    }
                }
                if (collision.gameObject.CompareTag("Player"))
                {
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
                    FriendStatus friend_status = collision.gameObject.GetComponent<FriendStatus>();
                    if(friend_status != null){
                        friend_status.Attacked(Attack, KnockPower);
                    }
                }
            }
        }
        if (mine_status == MineStatus.Boss && CollisionStayMode)
        {
            KingBossController = this.gameObject.transform.parent.transform.parent.GetComponent<KingBossControllerScript>();
            EnemyBossSimilarPlayerControllerScript = this.gameObject.transform.parent.transform.parent.GetComponent<EnemyBossSimilarPlayerControllerScript>();
            boss_status_player_similar = this.gameObject.transform.parent.transform.parent.GetComponent<BossStatusSimilarPlayer>();
            gun_boss_status = this.gameObject.transform.parent.transform.parent.GetComponent<GunBossStatusScript>();
            king_boss_status = this.gameObject.transform.parent.transform.parent.GetComponent<KingBossStatusScript>();
            // BossĚUII
            if (collision.CompareTag("Player"))
            {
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

    public void ColliderChange(bool mode)
    {
        if (!mode)
        {
            Destroy(boxCollider);
        }
        else
        {
            boxCollider = this.gameObject.AddComponent<BoxCollider2D>();
            boxCollider.size = ColliderSize;
            boxCollider.offset = ColliderOffSet;
            boxCollider.isTrigger = true;
        }
    }

    public void OneColliderChange(){
        Debug.Log("OneColliderChange------------------");
        Destroy(boxCollider);
        boxCollider = this.gameObject.AddComponent<BoxCollider2D>();
        boxCollider.size = ColliderSize;
        boxCollider.offset = ColliderOffSet;
        boxCollider.isTrigger = true;
    }

}
