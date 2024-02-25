using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyStatus : MonoBehaviour
{
    private Animator anim;
    private CharactorMovePermit charactor_move_permit;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Attacked(float attacked)
    {
        Debug.Log(attacked);
    }
}
