using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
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
    private BossStatus boss_status;
    private BossControllerScript boss_controller_script;
    private GameObject GameController;
    private StageControlScript stage_control;
    // Start is called before the first frame update
    void Start()
    {
        boss_controller_script = this.gameObject.GetComponent<BossControllerScript>();
        this.Boss = boss_controller_script.Boss;
        GameController = GameObject.FindWithTag("GameController");
        stage_control = GameController.GetComponent<StageControlScript>();
        boss_status = Boss.GetComponent<BossStatus>();
        if (Boss == null){
            Debug.LogError("ボスがnullです。 セットしてください。");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(boss_status.HP <= 0){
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
        stage_control.AlreadyKilledBossStageName.Add(SceneManager.GetActiveScene().name);
        if (Time.timeScale == 1){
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
