using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class StopCharactor : MonoBehaviour
{
    public enum StopOrMove {
        Stop,
        Move
    }
    [SerializeField] UnityEvent unity_events_stop;
    [SerializeField] UnityEvent unity_events_move;
    // Start is called before the first frame update

    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CharactorControl(StopOrMove stop_or_move)
    {
        if(stop_or_move == StopOrMove.Stop)
        {
            unity_events_stop.Invoke();
        }
        else
        {
            unity_events_move.Invoke();
        }

    }

}

