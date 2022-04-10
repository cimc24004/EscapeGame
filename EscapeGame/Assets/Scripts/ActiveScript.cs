using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActiveScript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void MineActive(){
        this.gameObject.SetActive(true);
    }


    public void MineUnActive(){
        this.gameObject.SetActive(false);
    }
}
