using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DontDestroyOnLoadObjectScript : MonoBehaviour
{
    static public DontDestroyOnLoadObjectScript instance;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    private void Awake()
    {
        if (instance == null)
        {

            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {

            Destroy(gameObject);
        }
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
