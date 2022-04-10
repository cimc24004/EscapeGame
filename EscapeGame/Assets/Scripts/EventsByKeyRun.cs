using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Sirenix.OdinInspector;
public class EventsByKeyRun : SerializedMonoBehaviour
{
    public Dictionary<KeyCode, UnityEvent> key_and_events;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // foreach(KeyValuePair<KeyCode, UnityEvent> key_and_event in key_and_events){
        //     if(Input.GetKeyDown(key_and_event.Key)){
        //         key_and_event.Value.Invoke();
        //     }
        // }
    }


}
