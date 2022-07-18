using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PositionDecideScript : MonoBehaviour
{
    // Start is called before the first frame update
    public static PositionDecideScript position_decide;
    GameObject Player;

    private void Awake()
    {
        position_decide = this;
    }
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        Player.transform.position = new Vector3(this.transform.position.x, this.transform.position.y, Player.transform.position.z);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
