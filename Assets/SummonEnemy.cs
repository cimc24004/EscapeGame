using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SummonEnemy : MonoBehaviour
{
    public GameObject SummonObject;
    Rigidbody2D rigid;



    public float UppingY;

    public float UppingSpeed;

    public float WaitingTime;

    float waiting;

    public float SummonCount;

    int summon_now_count;

    bool once = false;

    // Start is called before the first frame update
    void Start()
    {
        rigid = this.gameObject.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if(this.transform.position.y <= UppingY){
            Debug.Log("HelloWOrld");
            transform.position += new Vector3(0, UppingSpeed, 0);
        }else{
            waiting += Time.deltaTime;
            if(WaitingTime < waiting && !once){
                Instantiate(SummonObject, this.transform.position, Quaternion.identity);
                Destroy(this.gameObject);
                once = true;
            }
        }
    }
}
