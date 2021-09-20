using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class SamuraiSlashScript : MonoBehaviour
{
    public float FadeOutTime;

    public float speed;

    Rigidbody2D rigid;

    SpriteRenderer sprite_renderer;

    GameObject Player;

    float PlayerToEnemyone;

    Vector2 DefaultLocalScale;

    PlayerStatus player_status;
    PlayerMoveScript player_move;
    // Start is called before the first frame update
    void Start()
    {
        DefaultLocalScale = this.transform.localScale;
        sprite_renderer = this.gameObject.GetComponent<SpriteRenderer>();
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        Player = GameObject.FindWithTag("Player");
        player_status = Player.gameObject.GetComponent<PlayerStatus>();
        player_move = Player.gameObject.GetComponent<PlayerMoveScript>();
        if(Player.transform.position.x - this.transform.position.x > 0){
            PlayerToEnemyone = 1;
        }else{
            PlayerToEnemyone = -1;
        }
        this.transform.localScale = new Vector2(DefaultLocalScale.x * PlayerToEnemyone, DefaultLocalScale.y);
    }

    // Update is called once per frame
    void Update()
    {

        rigid.velocity = new Vector2(PlayerToEnemyone * speed, rigid.velocity.y);
        if(sprite_renderer !=  null){
            sprite_renderer.DOFade(0, FadeOutTime).SetLink(this.gameObject).SetEase(Ease.Linear).OnComplete(() => {
                player_move.RollPermit = true;
                Destroy(this.gameObject);
                sprite_renderer.DOKill();
            });
        }
    }

    private void OnTriggerStay2D(Collider2D collision) {
        if(collision.gameObject.tag == "Player"){
            Debug.Log("---------------------Slash");
            
            player_move.RollReset();
            player_move.RollPermit = false;
        }
    }
}
