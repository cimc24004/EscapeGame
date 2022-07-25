using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class SkillBookUI : MonoBehaviour
{
    public Text SkillExplanationTextUI;
    public Text SkillTitleNameTextUI;
    public Animator PlayerExplanationAnim;
    private CharactorMovePermit player_move_permit;
    public SkillBook skill_book;
    public string AnimName;
    public bool AnimPlayMode;
    // Start is called before the first frame update
    private void Awake()
    {
        player_move_permit = GameObject.FindWithTag("Player").GetComponent<CharactorMovePermit>();
    }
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
    public void Init()
    {
        Debug.Log("PlayerMovePermit: " + player_move_permit);
        player_move_permit.StopGO();
    }
    public void Close()
    {
        Destroy(skill_book.gameObject);
        player_move_permit.MoveGO();
    }
    public void Write(string _TitleText, string _ExplanationText)
    {
        SkillTitleNameTextUI.text = _TitleText;
        SkillExplanationTextUI.text = _ExplanationText;
    }

}
