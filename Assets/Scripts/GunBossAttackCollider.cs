using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class GunBossAttackCollider : MonoBehaviour
{
    PlayerStatus player_status;
    public GameObject GunBoss;
    GunBossStatusScript gun_boss_status;
    BossControllerOfBossGet boss_get_script;
    public enum KickOrStrike
    {
        Strike,
        Kick
    }
    public KickOrStrike kick_or_strike;
    // Start is called before the first frame update
    void Start()
    {
        player_status = GameObject.FindWithTag("Player").GetComponent<PlayerStatus>();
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
            if(kick_or_strike == KickOrStrike.Kick)
            {
                player_status.Attacked(gun_boss_status.Attack_kick, new Vector2(10, 0));
            }else if(kick_or_strike == KickOrStrike.Strike)
            {
                player_status.Attacked(gun_boss_status.Attack_strike, new Vector2(3, 0));
            }

        }
    }
}
