using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class EnemyStatus : MonoBehaviour
{
    public bool Damage = false;
    Animator anim;
    Rigidbody2D rigid;
    public float HP;
    public float Attack;

    public Slider HPSlider;
    PlayerSwordManControllerScript PlayerControllerScript;
    PlayerStatus player_status;
    EnemyAnimationChange enemy_animation_change;
    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        rigid = GetComponent<Rigidbody2D>();
        PlayerControllerScript = GameObject.FindWithTag("Player").GetComponent<PlayerSwordManControllerScript>();
        player_status = GameObject.FindWithTag("Player").GetComponent<PlayerStatus>();
        enemy_animation_change = this.gameObject.GetComponent<EnemyAnimationChange>();
        this.gameObject.transform.GetChild(0).gameObject.GetComponent<Canvas>().worldCamera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        if (HP <= 0)
        {
            Invoke("AttackEvent", 0.2f);
        }
        if(enemy_animation_change == null)
        {
            anim.SetBool("Damage", Damage);
        }
        if (this.transform.position.y <= -30)
        {
            HP--;
        }
    }


    public void Attacked(float Attacked)
    {
        Damage = true;
        StartCoroutine(DamageFalse());
        HP -= Attacked;
        HPSlider.value = HP / 100.0f;
        rigid.AddForce(new Vector2(PlayerControllerScript.gameObject.transform.localScale.x * player_status.KnockPower.x, player_status.KnockPower.y));
    }

    void AttackEvent()
    {
        Destroy(this.gameObject);
    }

    IEnumerator DamageFalse()
    {
        yield return new WaitForSeconds(0.5f);
        Damage = false;
    }


}