using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

using DG.Tweening;
public class DescTextScript : MonoBehaviour
{
    GameObject Player;

    float distance;

    public float distance_desc;

    public float TextFadeInTime;
    Text Mytext; 
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        Mytext = this.gameObject.GetComponent<Text>();
        Mytext.color = new Color(Mytext.color.r, Mytext.color.g, Mytext.color.b, 0);
    }

    // Update is called once per frame
    void Update()
    {
        if(Player == null){
            Player = GameObject.FindWithTag("Player");
        }
        distance = Mathf.Abs(Player.transform.position.x - this.transform.position.x);
        if(distance <= distance_desc){
            Mytext.DOFade(1, TextFadeInTime).SetEase(Ease.Linear).SetLink(this.gameObject);
        }
    }



}
