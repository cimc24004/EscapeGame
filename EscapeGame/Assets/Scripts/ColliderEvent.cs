using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System;
public class ColliderEvent : MonoBehaviour
{
    public UnityEvent collider_events;
    public UnityEvent collider_exit_events;
    private bool collider_once = false;
    public List<string> target_tags;
    public bool collider;
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (collider)
        {
            if (!collider_once)
            {
                collider_events.Invoke();
                collider_once = true;
            }
        }
        else
        {
            collider_once = false;
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collider = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collider = false;
            collider_exit_events.Invoke();
        }
    }
}
