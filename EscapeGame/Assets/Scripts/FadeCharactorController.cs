using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.Events;
using UnityEngine.UI;
public class FadeCharactorController : MonoBehaviour
{
    public enum FadeMode{
        FadeIn,
        FadeOut
    }
    public enum TargetFade
    {
        Sprite,
        Image
    }
    public FadeMode fade_mode;

    public bool StartMode;
    [Range(0,1)]
    public float FadeSpeed;
    SpriteRenderer sprite_renderer;
    private Image image;
    public UnityEvent after_fade_event;
    public TargetFade target_fade;
    // Start is called before the first frame update
    void Start()
    {
        sprite_renderer = this.gameObject.GetComponent<SpriteRenderer>();
        image = this.gameObject.GetComponent<Image>();
        if(StartMode){
            DoFade(fade_mode);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DoFade(FadeMode fade_mode){
        if(target_fade == TargetFade.Sprite)
        {
            if (fade_mode == FadeMode.FadeIn)
            {
                sprite_renderer.color = new Color(sprite_renderer.color.r, sprite_renderer.color.g, sprite_renderer.color.b, 0);
                sprite_renderer.DOFade(1, FadeSpeed).SetLink(this.gameObject).SetEase(Ease.Linear).OnComplete(() => {
                    after_fade_event.Invoke();
                    sprite_renderer.DOKill();
                });
            }
            else
            {
                sprite_renderer.color = new Color(sprite_renderer.color.r, sprite_renderer.color.g, sprite_renderer.color.b, 1);
                sprite_renderer.DOFade(0, FadeSpeed).SetLink(this.gameObject).SetEase(Ease.Linear).OnComplete(() => {
                    after_fade_event.Invoke();
                    sprite_renderer.DOKill();
                });
            }
        }
        else if(target_fade == TargetFade.Image)
        {
            if (fade_mode == FadeMode.FadeIn)
            {
                image.color = new Color(image.color.r, image.color.g, image.color.b, 0);
                image.DOFade(1, FadeSpeed).SetLink(this.gameObject).SetEase(Ease.Linear).OnComplete(() => {
                    after_fade_event.Invoke();
                    image.DOKill();
                });
            }
            else
            {
                image.color = new Color(image.color.r, image.color.g, image.color.b, 1);
                image.DOFade(0, FadeSpeed).SetLink(this.gameObject).SetEase(Ease.Linear).OnComplete(() => {
                    after_fade_event.Invoke();
                    image.DOKill();
                });
            }
        }

    }
    public void FadeReset()
    {
        if(TargetFade.Sprite == target_fade)
        {
            sprite_renderer.color = new Color(sprite_renderer.color.r, sprite_renderer.color.g, sprite_renderer.color.b, 1);
        }else if(TargetFade.Image == target_fade)
        {
            image.color = new Color(image.color.r, image.color.g, image.color.b, 1);
        }
    }
}
