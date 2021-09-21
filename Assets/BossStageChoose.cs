using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossStageChoose : MonoBehaviour
{
    GameObject DontDestroyOnLoad;
    // Start is called before the first frame update
    void Start()
    {
        DontDestroyOnLoad = GameObject.FindWithTag("DontDestroyOnLoad");
        if(DontDestroyOnLoad != null)
        {
            Destroy(DontDestroyOnLoad);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
