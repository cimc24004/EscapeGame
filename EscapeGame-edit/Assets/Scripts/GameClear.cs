using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameClear : MonoBehaviour
{
    GameObject DontDestroyOnLoad_a;
    // Start is called before the first frame update
    void Start()
    {
        DontDestroyOnLoad_a = GameObject.FindWithTag("DontDestroyOnLoad");
        Destroy(DontDestroyOnLoad_a);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
