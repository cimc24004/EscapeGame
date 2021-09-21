using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class AfterBossDeathEventScript : MonoBehaviour
{
    public UnityEvent DeathEvent;
    GameObject Boss;
    public bool OnceEventRun;
    bool once = false;
    // Start is called before the first frame update
    void Start()
    {
        Boss = this.gameObject.GetComponent<BossControllerOfBossGet>().BossGet;
    }

    // Update is called once per frame
    void Update()
    {
        if(Boss == null)
        {
            if (OnceEventRun)
            {
                if (!once)
                {
                    AfterDeathEvent();
                }
                once = true;
            }
            else
            {
                AfterDeathEvent();
            }
        }
    }

    public void AfterDeathEvent()
    {

        DeathEvent.Invoke();
    }
}
