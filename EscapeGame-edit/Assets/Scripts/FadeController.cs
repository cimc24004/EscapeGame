using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.Events;
public class FadeController : MonoBehaviour
{
   public enum Fade{
       FadeIn,
       FadeOut
   }

    public Fade fade;
    public float FadeSpeed;
    public float FadeWaitTime = 0f;
    public CanvasGroup canvas_group;

    public bool StartFade;

    private Tweener tweener;
    public UnityEvent FadeInEndEvent;
    public UnityEvent FadeOutEndEvent;
    // Start is called before the first frame update
    void Start()
    {
        if(StartFade){
            DoFade(fade);

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DoFade(Fade target_fade){
        if(target_fade == Fade.FadeIn){
            canvas_group.DOFade(1, FadeSpeed).SetEase(Ease.Linear).SetAutoKill(false).SetLink(canvas_group.gameObject).OnComplete(() => {
                StartCoroutine(WaitTimeFadeEvent(FadeWaitTime, true));
            });;
        }else if(target_fade == Fade.FadeOut){
            canvas_group.alpha = 1;
            canvas_group.DOFade(0, FadeSpeed).SetEase(Ease.Linear).SetAutoKill(false).SetLink(canvas_group.gameObject).OnComplete(() => {
                StartCoroutine(WaitTimeFadeEvent(FadeWaitTime, false));
            });
        }
    }
    public void FadeIn(){
        canvas_group.DOFade(1, FadeSpeed).SetEase(Ease.Linear).SetAutoKill(false).SetLink(canvas_group.gameObject).OnComplete(() => {
            StartCoroutine(WaitTimeFadeEvent(FadeWaitTime, true));
        });;
    }
    public void FadeOut(){
        canvas_group.DOFade(0, FadeSpeed).SetEase(Ease.Linear).SetAutoKill(false).SetLink(canvas_group.gameObject).OnComplete(() => {
            FadeOutEndEvent.Invoke();
            StartCoroutine(WaitTimeFadeEvent(FadeWaitTime, false));
        });;
    }
    public void DoFadeFromControl(float target_fade){
        canvas_group.DOFade(target_fade, FadeSpeed).SetEase(Ease.Linear).SetLink(this.gameObject);
    }

    public IEnumerator WaitTimeFadeEvent(float time, bool fade_in){
        yield return new WaitForSeconds(time);
        if(fade_in == true){
            FadeInEndEvent.Invoke();
        }else{
            FadeOutEndEvent.Invoke();
        }
    }
    public IEnumerator WaitTimeFadeOutEvent(float time){
        yield return new WaitForSeconds(time);
    }
}
