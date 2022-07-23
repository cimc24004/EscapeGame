using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class SkillBook : MonoBehaviour
{
    private GameObject Player;
    public string GiveSkillName;
    private Animator anim;
    private GameObject GameController;
    public Text SkillGetText;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        GameController = GameObject.FindWithTag("GameController");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
