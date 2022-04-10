using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GardParryControllerScript : MonoBehaviour
{
    public bool GardAndAttackedSameTime;

    public float ParryPossibleWhileTime;
    float ParryPossibleWhileTimeNow;

    public float AttackUP;

    bool once = false;

    public bool ParryNow;

    HitEffectActiveScript hit_effect_active;
    // Start is called before the first frame update
    void Start()
    {
        hit_effect_active = this.gameObject.GetComponent<HitEffectActiveScript>();
    }
    public void GardParry(){
        

    }

    // Update is called once per frame
    void Update()
    {
        if(GardAndAttackedSameTime){
            ParryPossibleWhileTimeNow += Time.deltaTime;
            if(ParryPossibleWhileTime < ParryPossibleWhileTimeNow){
                ParryNow = true;
                if(!once){
                    hit_effect_active.GardParryOn();
                    once = true;
                }

            }
        }else{
            ParryNow = false;
            once = false;

            ParryPossibleWhileTimeNow = 0;
        }
    }

   
}
