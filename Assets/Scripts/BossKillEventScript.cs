using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossKillEventScript : MonoBehaviour
{
    GameObject Boss;
    // Start is called before the first frame update
    void Start()
    {
        Boss = GameObject.FindWithTag("Boss");
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(Boss);
        if(Boss == null){
            this.gameObject.GetComponent<SceneMoveScript>().SceneMove();
        }
    }
}
