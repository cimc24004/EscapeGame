using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.Events;
public class BossControllerEvent : MonoBehaviour
{
    public enum WallShowOrHide{
        Show,
        Hide
    }

    public GameObject[] Walls;
    public UnityEvent EventStart;
    public UnityEvent EventEnd;
    public UnityEvent AfterBossDeathEvent;
    public CanvasGroup BossUI;
    private bool after_boss_once_event;
    private GameObject Boss;
    private BossControllerScript boss_controller_script;
    // Start is called before the first frame update
    void Start()
    {
        boss_controller_script = this.gameObject.GetComponent<BossControllerScript>();
        this.Boss = boss_controller_script.Boss;
        if(Boss == null){
            Debug.LogError("ボスがnullです。 セットしてください。");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(Boss == null){
            //セットしていたボスがいなくなったら(死んだら)
            if(!after_boss_once_event){
                Debug.Log("boss_event_once---------------------------");
                BossDeathEventInvoke();
                after_boss_once_event = true;
            }
        }
    }

    public void OthersEvent(bool _Active){
        foreach(GameObject Wall in Walls)
        {
            Wall.SetActive(_Active);
        }
        if(_Active){
            Debug.Log("BOSSUI_DOFADE");
            BossUI.DOFade(1, 1);
        }
    }

    public void BossDeathEventInvoke(){
        AfterBossDeathEvent.Invoke();
        if(Time.timeScale == 1){
            Time.timeScale = 0.4f;
            StartCoroutine(Coroutine.WaitByTime(0.7f, () => {
                Time.timeScale = 1f;
            }));
        }
    }
    public void EventEndInvoke(){
        EventEnd.Invoke();
    }
    public void EventStartInvoke(){
        EventStart.Invoke();
    }
    public void DisplayDOAnimation(CanvasGroup canvas_group){
        canvas_group.DOFade(1, 1).SetLink(this.gameObject).SetEase(Ease.Linear);
    }
    
}
