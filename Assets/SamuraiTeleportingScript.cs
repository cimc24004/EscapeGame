using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class SamuraiTeleportingScript : MonoBehaviour
{
    public Vector2 Direction;
    SpriteRenderer sprite_renderer;
    // Start is called before the first frame update
    void Start()
    {
        this.transform.localScale = Direction;
        sprite_renderer = this.gameObject.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        sprite_renderer.DOFade(0, 1).SetEase(Ease.Linear).SetLink(this.gameObject).OnComplete(() =>
        {
            sprite_renderer.DOKill();
            Destroy(this.gameObject);
        });
    }
}
