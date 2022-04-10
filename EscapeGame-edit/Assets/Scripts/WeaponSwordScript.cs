using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponSwordScript : MonoBehaviour
{
    Rigidbody2D rigid;

    public List<GameObject> Weapons;

    public float DestroyTime;

    bool Col;

    public MoveToTargetWeapon move_to_target_weapon;

    AttackColliderEvent AttackCollider;

    public AudioSource audioSource;

    SoundsController sounds_controller;

    GameObject Player;

    CameraShakeScript camera_shake_script;

    public float ShakeRange;

    string ColliderTagName;

    string ColliderName;

    public GameObject LiftSwordObject;
    // Start is called before the first frame update
    void Start()
    {
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        GameObject Weapon = Instantiate(Weapons[Random.Range(0, Weapons.Count)],  this.transform.position, Quaternion.Euler(0, 0, 90), this.transform);
        AttackCollider = Weapon.GetComponent<AttackColliderEvent>();
        AttackCollider.MyParent = this.gameObject;
        AttackCollider.EnemyObject = this.gameObject;
        AttackCollider.Attackto_or = AttackColliderEvent.AttackToOr.Player;
        AttackCollider.mine_status = AttackColliderEvent.MineStatus.Enemy;
        sounds_controller = this.gameObject.GetComponent<SoundsController>();
        camera_shake_script = Camera.main.gameObject.GetComponent<CameraShakeScript>();

        Player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.position = new Vector3(this.transform.position.x, this.transform.position.y, 0);
        if(Col){
            move_to_target_weapon.SwordHasDestroy = true;
            if(rigid.bodyType != RigidbodyType2D.Static){
                rigid.velocity = Vector2.zero;   
            }
            rigid.bodyType = RigidbodyType2D.Static;
            Destroy(this.gameObject, DestroyTime);
        }
        if(Vector2.Distance(this.transform.position, Player.transform.position) > 100){
            Col = true;
        }
    }

    private void OnCollisionStay2D(Collision2D other) {
        Col = true;
    }
    private void OnTriggerEnter2D(Collider2D other) {
        // audioSource.PlayOneShot(sounds_controller.audios["LiftSword"]);
        // Instantiate(LiftSwordObject);
        if(Vector2.Distance(this.transform.position, Player.transform.position) <= ShakeRange){
            Debug.Log("Distance Range---------------------");
            StartCoroutine(camera_shake_script.Shake(0.15f, 0.1f));
        }
        ColliderTagName = other.tag;
        ColliderName = other.name;
        Debug.Log("OnTriggerEnterSword---------");
    }
    private void OnCollisionEnter2D(Collision2D other) {
        // audioSource.PlayOneShot(sounds_controller.audios["LiftSword"]);
        // Instantiate(LiftSwordObject);
        if(Vector2.Distance(this.transform.position, Player.transform.position) <= ShakeRange){
            camera_shake_script.Shake(0.15f, 0.4f);
        }
        Debug.Log("OnCollisionEnterSword---------");
    }
    private void OnTriggeStay2D(Collider2D other) {
        Col = true;
    }
}
