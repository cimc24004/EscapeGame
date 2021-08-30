using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitEffectActiveScript : MonoBehaviour
{
    public GameObject HitEffectObject;
    // Start is called before the first frame update
    void Start()
    {
        HitEffectObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ActiveOn(){
        if(!HitEffectObject.activeSelf && HitEffectObject != null){
            HitEffectObject.SetActive(true);
            HitEffectObject.GetComponent<Animator>().Play("HitEffect", 0, 0);
        }

    }
}
