using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SamuraiBossStatus : MonoBehaviour
{
    public float HP;
    public float Attack;

    public Vector2 KnockPower;

    public GameObject[] AttackColliders;

    // Start is called before the first frame update
    void Start()
    {
        foreach(GameObject AttackCollider in AttackColliders){
            AttackColliderEvent attack_collider_event = AttackCollider.GetComponent<AttackColliderEvent>();
            attack_collider_event.KnockPower = this.KnockPower;
            attack_collider_event.Attack = this.Attack;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Attacked(){

    }
}
