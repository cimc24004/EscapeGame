using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Sirenix.OdinInspector;
public class WeaponSwordMoveToStopExit : SerializedMonoBehaviour
{
    public GameObject StopWeaponExit;

    public float WeaponMovespeed;

    public LookAtTarget look_at_target;
    GameObject Player;

    float aim;
    
    bool once;

    public bool MoveComplete;
    Rigidbody2D rigid;

    AudioSource audioSource;
    // Start is called before the first frame update
    void Start()
    {
        
        Player = GameObject.FindWithTag("Player");
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
        rigid.bodyType = RigidbodyType2D.Static;
        audioSource = this.gameObject.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(look_at_target.LookEnd && !once){
            this.transform.DOMove(StopWeaponExit.transform.position, WeaponMovespeed).SetLink(this.gameObject).SetEase(Ease.Linear)
            .SetEase(Ease.Linear).SetLink(this.gameObject).OnComplete(() => {
                rigid.bodyType = RigidbodyType2D.Dynamic;
                MoveComplete = true;
                audioSource.PlayOneShot(audioSource.clip);
            });
            once = true;
        }
    }


}
