using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;
public class AnimationFadeLoop : MonoBehaviour
{
    SpriteRenderer sprite_renderer;
    
    public float fadeSpeed;

    public float EndAlpha = 0;
    float nowFade;
    // Start is called before the first frame update
    void Start()
    {
        sprite_renderer = this.gameObject.GetComponent<SpriteRenderer>();
        sprite_renderer.DOFade(EndAlpha, fadeSpeed).SetLink(this.gameObject).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo);
    }

    // Update is called once per frame
    void Update()
    {
        // if(sprite_renderer != null){
            // sprite_renderer.DOFade(0, fadeSpeed).SetLink(this.gameObject).SetEase(Ease.Flash, 100, 1).OnComplete(() => {
            // sprite_renderer.DOFade(0, fadeSpeed).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo).OnComplete(() => {
            //     Debug.Log("Complete----------------");
            //     sprite_renderer.color = new Color(sprite_renderer.color.r, sprite_renderer.color.g, sprite_renderer.color.b, 1);
            // });
                // if(nowFade == 0){
                //     nowFade = 1;
                // }else{
                //     nowFade = 0;
                // }
            // });
        // }
    }
}
