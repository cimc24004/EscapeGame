using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PositionDecideScript : MonoBehaviour
{
    // Start is called before the first frame update
    GameObject Player;
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        Player.transform.position = this.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
