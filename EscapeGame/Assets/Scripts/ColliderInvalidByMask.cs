using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColliderInvalidByMask : MonoBehaviour
{
    public LayerMask InvalidTargetMask;
    
    private Collider2D my_collider;
    // Start is called before the first frame update
    void Start()
    {
        my_collider = this.gameObject.GetComponent<Collider2D>();
        List<GameObject> target_objects = GameObjectPlus.FindGameObjectsWithLayerMask(InvalidTargetMask);
        Debug.Log(target_objects);
        if(target_objects != null && target_objects.Count != 0){
            foreach(GameObject target_object in target_objects){
                Collider2D target_collider = target_object.GetComponent<Collider2D>();
                if(target_collider != null){
                    Physics2D.IgnoreCollision(my_collider, target_collider);
                }
            }
        }    

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
