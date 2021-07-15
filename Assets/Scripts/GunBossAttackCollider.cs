using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class GunBossAttackCollider : MonoBehaviour
{
    PlayerStatus player_status;
    PlayerStatusGunMan player_status_gun_man;
    public GameObject GunBoss;
    GunBossStatusScript gun_boss_status;
    BossControllerOfBossGet boss_get_script;

    GameObject Player;
    public enum KickOrStrike
    {
        Strike,
        Kick
    }
    public KickOrStrike kick_or_strike;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        player_status = Player.GetComponent<PlayerStatus>();
        player_status_gun_man = Player.GetComponent<PlayerStatusGunMan>();
        gun_boss_status = GunBoss.GetComponent<GunBossStatusScript>();
        this.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            if (kick_or_strike == KickOrStrike.Kick)
            {
                if (gun_boss_status.SpecialAttackMode)
                {
                    //Instantiate(ExplosionObject, collision.gameObject.transform.position, Quaternion.identity);
                }
                if(player_status != null)
                {
                    if (!player_status.BlockDefenseHere)
                    {
                        player_status.Attacked(gun_boss_status.Attack_kick, new Vector2(10, 0));

                    }
                    player_status.BlockDefenseHere = false;
                }else if(player_status_gun_man != null)
                {
                    player_status_gun_man.Attacked(gun_boss_status.Attack_kick, new Vector2(10, 0));
                }
            }
            else if (kick_or_strike == KickOrStrike.Strike)
            {
                if(player_status != null)
                {
                    if (!player_status.BlockDefenseHere)
                    {
                        player_status.Attacked(gun_boss_status.Attack_strike, new Vector2(3, 0));
                    }
                    player_status.BlockDefenseHere = false;
                }else if(player_status_gun_man != null)
                {
                    player_status_gun_man.Attacked(gun_boss_status.Attack_strike, new Vector2(3, 0));
                }

            }
        }
        //gun_boss_status.AttackColliderMode = true;
    }
}
