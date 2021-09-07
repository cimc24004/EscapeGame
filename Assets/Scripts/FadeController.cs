using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class FadeController : MonoBehaviour
{
   public enum Fade{
       FadeIn,
       FadeOut
   }

    public Fade fade;
    public float FadeSpeed;
    public CanvasGroup canvas_group;

    public bool StartFade;

    Tweener tweener;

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
                
            });;
        }else if(target_fade == Fade.FadeOut){
            canvas_group.alpha = 1;
            canvas_group.DOFade(0, FadeSpeed).SetEase(Ease.Linear).SetAutoKill(false).SetLink(canvas_group.gameObject).OnComplete(() => {
                // canvas_group.DOKill();
            });
        }
    }

    public void DoFadeFromControl(float target_fade){
        canvas_group.DOFade(target_fade, FadeSpeed);
    }
}
