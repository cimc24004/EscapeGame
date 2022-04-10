using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Sirenix.OdinInspector;
public class MagicAreaScript : SerializedMonoBehaviour
{
    public float ApperingChildTime;

    float ApperingChildTimeNow;
    public GameObject[] ChildMagicAreas;

    public GameObject TargetMagicCollider;

    int NowApperingChild = 0;

    public bool AllAnimationApper;

    public float StartApperTime;

    float StartApperTimeNow;

    [ShowIf("AllAnimationApper")] public float FadeSpeed;

    public bool AllApper;

    public float AllApperAfterTimeToStartAttack;

    public float AttackWhileTime;

    float AttackWhileTimeNow;

    float AllApperAfterTimeToStartAttackNow;

    bool once = false;
    
    Animator TargetMagicColliderAnimator;
    // Start is called before the first frame update
    void Start()
    {
        foreach(GameObject ChildMagicArea in ChildMagicAreas){
            Debug.Log(ChildMagicArea.name);
            if(AllAnimationApper){
                SpriteRenderer sprite_renderer = ChildMagicArea.GetComponent<SpriteRenderer>();
                sprite_renderer.color = new Color(sprite_renderer.color.r, sprite_renderer.color.g, sprite_renderer.color.b, 0); 
            }
            ChildMagicArea.SetActive(false);
        }
            TargetMagicCollider.SetActive(false);
        TargetMagicColliderAnimator = TargetMagicCollider.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
        StartApperTimeNow += Time.deltaTime;
        if(StartApperTime < StartApperTimeNow){
            ApperingChildTimeNow += Time.deltaTime;
            if(ApperingChildTime < ApperingChildTimeNow && NowApperingChild < ChildMagicAreas.Length){
                Debug.Log("---------------");
                if(AllAnimationApper){
                    ChildMagicAreas[NowApperingChild].SetActive(true);
                    SpriteRenderer sprite_renderer = ChildMagicAreas[NowApperingChild].GetComponent<SpriteRenderer>();
                    sprite_renderer.DOFade(1, FadeSpeed).SetEase(Ease.Linear).SetLink(this.gameObject).OnComplete(() => {
                        sprite_renderer.DOKill();
                    });
                }else{
                    ChildMagicAreas[NowApperingChild].SetActive(true);
                }
                NowApperingChild += 1;
                ApperingChildTimeNow = 0;
            }
        }
        if(NowApperingChild > ApperingChildTime){
            AllApper = true;
        }
        if(AllApper){
            AllApperAfterTimeToStartAttackNow += Time.deltaTime;
            if(AllApperAfterTimeToStartAttack < AllApperAfterTimeToStartAttackNow){
                if(!once){
                    AttackGo();
                    once = true;
                }
                AttackWhileTimeNow += Time.deltaTime;
                if(AttackWhileTimeNow > AttackWhileTime){
                    TargetMagicColliderAnimator.SetBool("LaserDisapper", true);
                }
            }
        }
    }

    public void AttackGo(){
        TargetMagicCollider.SetActive(true);
        
    }
}
