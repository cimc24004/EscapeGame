using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class SkillBookUI : MonoBehaviour
{
    public Text SkillExplanationTextUI;
    public Text SkillTitleNameTextUI;
    public Animator PlayerExplanationAnim;
    public string AnimName;
    public bool AnimPlayMode;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (AnimPlayMode)
        {
            PlayerExplanationAnim.Play(AnimName);
        }
    }

    public void Write(string _TitleText, string _ExplanationText)
    {
        SkillTitleNameTextUI.text = _TitleText;
        SkillExplanationTextUI.text = _ExplanationText;
    }

}
