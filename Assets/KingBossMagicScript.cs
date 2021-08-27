using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KingBossMagicScript : MonoBehaviour
{
    public GameObject Lighting, EnemySummon,EnemyAvatorCreatePositionObject, LightingSoundObject, LightingPositionObject;

    public float MaxUpPositionYOfSummon;
    
    public enum AttackMagic{
        Lighting,
        Summon
    }

    GameObject Player;
    
    KingBossStatusScript king_boss_status;

    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        king_boss_status = this.gameObject.GetComponent<KingBossStatusScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Player == null){
            Player = GameObject.FindWithTag("Player");
        }
    }

    public void LightingCreate(){
        float y = LightingPositionObject.transform.position.y;
        float x = Player.transform.position.x;
        GameObject LightingObject = Instantiate(Lighting, new Vector2(x, y), Quaternion.identity);
        Instantiate(LightingSoundObject,this.transform.position, Quaternion.identity);
        LightingDownScript lighting_down = LightingObject.GetComponent<LightingDownScript>();
        lighting_down.Attack = king_boss_status.Attack / 2;
    }

    public void SummonEnemy(){
        int R = Random.Range(1, 3);
        GameObject enemy_avator = Instantiate(EnemySummon,new Vector2(this.transform.position.x + R, EnemyAvatorCreatePositionObject.transform.position.y), Quaternion.identity);
        SummonEnemy summon_enemy_script = enemy_avator.GetComponent<SummonEnemy>();
        summon_enemy_script.UppingY = MaxUpPositionYOfSummon;

    }
}
