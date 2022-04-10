using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitEffectActiveScript : MonoBehaviour
{
    public GameObject HitEffectObject;

    public GameObject HitEffectGardObject;

    public GameObject GardParryEffectObject;

    BossStatus boss_status;
    EnemyStatus enemy_status;


    bool AttackedPermit;

    Animator HitEffectAnimator;
    Animator GardHitEffectAnimator;

    Animator GardParryEffectAnimator;

    public string HitEffectName = "HitEffect2";
    public string TakeHitName = "TakeHit";
    public string GardParrryName = "GardParry";
    // Start is called before the first frame update
    void Start()
    {
        if(HitEffectObject != null){
            HitEffectObject.SetActive(false);
            HitEffectAnimator = HitEffectObject.GetComponent<Animator>();
        }
        if(HitEffectGardObject != null){
            HitEffectGardObject.SetActive(false);
            GardHitEffectAnimator = HitEffectGardObject.GetComponent<Animator>();
        }
        if(GardParryEffectObject != null){
            GardParryEffectObject.SetActive(false);
            GardParryEffectAnimator = GardParryEffectObject.GetComponent<Animator>();
        }
        boss_status = this.gameObject.GetComponent<BossStatus>();
        enemy_status = this.gameObject.GetComponent<EnemyStatus>();

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ActiveOn(){
        if(!HitEffectObject.activeSelf && HitEffectObject != null){
            if(boss_status != null){
                AttackedPermit = boss_status.AttackedPermit;
            }else if(enemy_status != null){
                AttackedPermit = enemy_status.AttackedPermit;
            }
            if(boss_status != null || enemy_status != null){
                if(AttackedPermit){
                    HitEffectObject.SetActive(true);
                    HitEffectAnimator.Play(HitEffectName, 0, 0);
                }
            }else if(this.gameObject.tag == "Player"){
                HitEffectObject.SetActive(true);
                HitEffectAnimator.Play(HitEffectName, 0, 0);
            }
                
        }

    }

    public void ActiveGardOn(){
        Debug.Log("ActiveGarDOn---------------------------");
        if(!HitEffectGardObject.activeSelf && HitEffectGardObject != null){
            HitEffectGardObject.SetActive(true);
            GardHitEffectAnimator.Play(TakeHitName, 0, 0);
        }

    }  

    public void GardParryOn(){
        if(!GardParryEffectObject.activeSelf && GardParryEffectObject != null){
            GardParryEffectObject.SetActive(true);
            GardParryEffectAnimator.Play(GardParrryName, 0, 0);
        }
    }
}
