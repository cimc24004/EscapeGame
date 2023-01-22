using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System;
public class ColliderEvent : MonoBehaviour
{
    public UnityEvent collider_events;
    public List<string> target_tags;
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (target_tags.Contains(collision.gameObject.tag))
        {
            collider_events.Invoke();
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (target_tags.Contains(collision.gameObject.tag))
        {
            collider_events.Invoke();
        }
    }
}
