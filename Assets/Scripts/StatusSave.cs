using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatusSave : MonoBehaviour
{
    public float HP;
    public float Attack;
    public float AttackUp;
    public float InitAttack;
    public Vector2 KnockPower;

    public Vector3 MyPosition;

    public GameObject DefaultObject;

    public float Defense;

    public float SpecialAttackIncreaseTime;
    public float SpecialAttackIncreaseTimeForIncreaseGeji;

    public float SpecialAttackDecreaseTime;
    public float SpecialAttackDecreaseTimeForDecreaseGeji;

    public float SpecialAttackRange;

    GameObject Player;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {

        //MyPosition = Player.transform.position;
    }
}
