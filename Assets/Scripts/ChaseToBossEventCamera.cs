using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChaseToBossEventCamera : MonoBehaviour
{
    GameObject TargetBoss;
    GameObject Player;
    GameObject BossController;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        BossController = GameObject.FindWithTag("BossController");
        TargetBoss = BossController.GetComponent<BossControllerScript>().Boss;

    }

    // Update is called once per frame
    void Update()
    {
    }

    public void ChaseToBoss()
    {
    }
}
