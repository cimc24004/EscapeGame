using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GardObjectColliderScript : MonoBehaviour
{
    PlayerStatus player_status;
    GameObject Parent;
    public bool GardCollider;
    GameObject Boss;

    HitEffectActiveScript hit_effect_active_script;

    public GameObject TargetColliderObject;
    // Start is called before the first frame update
    void Start()
    {
        player_status = GameObject.FindWithTag("Player").GetComponent<PlayerStatus>();
        Parent = this.transform.parent.gameObject;
        this.gameObject.SetActive(false);
        hit_effect_active_script = Parent.gameObject.GetComponent<HitEffectActiveScript>();
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.name == "AttackColliderCheck" || collision.gameObject.tag == "AttackCollider")
        {
            AttackColliderCheck attack_collider_check = collision.gameObject.GetComponent<AttackColliderCheck>();
            if (attack_collider_check.Collider)
            {
                player_status.GardAttacked();
            }
        }
    }
}
