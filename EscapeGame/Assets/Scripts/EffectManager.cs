using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class EffectManager : MonoBehaviour
{
    public enum EffectMode{
        Store,
        Dush
    }
    public GameObject StoreEffect;
    
    public GameObject DushPrefab;
    public GameObject DushPrefabCreatePosition;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void EffectShow(EffectMode effect_mode){
        if(EffectMode.Store == effect_mode){
            StoreEffect.SetActive(true);
        }
    }
    public void EffectHide(EffectMode effect_mode){
        if(EffectMode.Store == effect_mode){
            StoreEffect.SetActive(false);
        }
    }
    public void EffectCreateWithPrefab(EffectMode effect_mode){
        if(effect_mode == EffectMode.Dush){
            Instantiate(DushPrefab, DushPrefabCreatePosition.transform.position, Quaternion.identity);
        }
    }
}
