using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HoursePlayerController : MonoBehaviour
{
    private float x;
    private float y;

    public float speed;
    public AudioSource HorseRunSound;
    private Rigidbody2D rigid;
    private Animator anim;
    private bool HorseRunSoundOnce = false;
    private int Direction = 1;
    private Vector2 DefaultLocalScale;
    // Start is called before the first frame update
    void Start()
    {
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        anim = this.gameObject.GetComponent<Animator>();
        DefaultLocalScale = this.transform.localScale;
    }

    // Update is called once per frame
    void Update()
    {
        x = Input.GetAxis("Horizontal");
        y = Input.GetAxis("Vertical");
        if(x > 0){
            Direction = 1;
        }else if(x < 0){
            Direction = -1;
        }
        this.transform.localScale = new Vector2(DefaultLocalScale.x * Direction, DefaultLocalScale.y);
        if(x != 0){
            if(!HorseRunSoundOnce){
                HorseRunSound.PlayDelayed(1f);
                HorseRunSoundOnce = true;
            }
            anim.SetBool("Run", true);
        }else{
            HorseRunSound.Stop();
            HorseRunSoundOnce = false;
            anim.SetBool("Run", false);
        }
    }

    void FixedUpdate()
    {
        rigid.velocity = new Vector2(x * speed, rigid.velocity.y);

    }
}
