using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class LongAttackScript : MonoBehaviour
{
    public GameObject LongAttackObject;

    public UnityEvent LongAttackFunction;

    public GameObject LongAttackCreatePositionObject;

    public bool LongAttackGo;

    public float LongAttackSpeed;

    public Vector2 KnockPower;

    public float LongAttack;

    float EnemyToPlayer;

    int MinusOrPlusPlayer;

    GameObject Player;

    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if(Player == null){
            Player = GameObject.FindWithTag("Player");
        }
        EnemyToPlayer = this.transform.position.x - Player.transform.position.x;
        if(EnemyToPlayer > 0){
            MinusOrPlusPlayer = -1;
        }else{
            MinusOrPlusPlayer = 1;
        }
    }

    public void LongAttackObjectCreate(){
        GameObject LongAttackPrefab = Instantiate(LongAttackObject, LongAttackCreatePositionObject.transform.position, Quaternion.identity);
        ArrowScript arrow_script = LongAttackPrefab.GetComponent<ArrowScript>();
        arrow_script.MyParent = this.gameObject;
        arrow_script.DurationThrow = MinusOrPlusPlayer;
        arrow_script.SpeedSetAndGO(LongAttackSpeed, LongAttackSpeed, KnockPower);
    }
}
