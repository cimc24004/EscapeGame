using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitEffectCreateScript : MonoBehaviour
{
    public GameObject HitEffectPrefab;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if(other.gameObject.tag == "Boss" || other.gameObject.tag == "Enemy"){
            Vector2 TargetPos = new Vector2(other.transform.position.x, this.transform.position.y + 0.5f);
            Instantiate(HitEffectPrefab, TargetPos, Quaternion.identity, other.transform);
        }
    }
}
