using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackColliderCheck : MonoBehaviour
{
    public bool Collider;
    public List<GameObject> Targets;
    public List<string> TargetObjectsTagName;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!Collider)
        {
            Targets.Clear();
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {

        if (TargetObjectsTagName.Contains(collision.gameObject.tag))
        {
            if (!Targets.Contains(collision.gameObject))
            {
                Targets.Add(collision.gameObject);
            }
            Collider = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (TargetObjectsTagName.Contains(collision.gameObject.tag))
        {
            Targets.Clear();
            Collider = false;
        }
    }
}
