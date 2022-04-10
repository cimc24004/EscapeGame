using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChaseToBossEventCamera : MonoBehaviour
{
    public GameObject TargetBoss;
    GameObject Player;
    GameObject BossController;

    public float ChaseSpeed;

    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        BossController = GameObject.FindWithTag("BossController");
        if(TargetBoss == null){
            TargetBoss = BossController.GetComponent<BossControllerScript>().Boss;
        }

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 Target_transform = new Vector3(TargetBoss.transform.position.x, this.transform.position.y, this.transform.position.z);
        this.transform.position = Vector3.Lerp(this.transform.position, Target_transform, ChaseSpeed);
    }

    public void ChaseToBoss()
    {
    }
}
