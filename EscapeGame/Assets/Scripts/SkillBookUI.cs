using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
public class SkillBookUI : MonoBehaviour
{
    public Text SkillExplanationTextUI;
    public Text SkillTitleNameTextUI;
    public Animator PlayerExplanationAnim;
    private CharactorMovePermit player_move_permit;
    private CanvasGroup canvas_group;
    public SkillBook skill_book;
    public string AnimName;
    public bool AnimPlayMode;
    private Tween skill_ui_dotween;
    private GameObject GameController;
    // Start is called before the first frame update
    private void Awake()
    {
    }
    void Start()
    {
        canvas_group = this.gameObject.GetComponent<CanvasGroup>();
    }

    // Update is called once per frame
    void Update()
    {
        if (AnimPlayMode)
        {
            PlayerExplanationAnim.Play(AnimName);
        }
    }
    public void Init(GameObject GameController)
    {
        this.GameController = GameController;
        Debug.Log("‚±‚±‚Í’Ê‚é‚©");
        skill_ui_dotween = canvas_group.DOFade(1, 1).SetEase(Ease.Linear).SetLink(GameController);
        Debug.Log("‚±‚±‚Í’Ê‚é‚©2");
        player_move_permit = GameObject.FindWithTag("Player").GetComponent<CharactorMovePermit>();
        player_move_permit.StopGO();
    }
    public void Close()
    {
        canvas_group.alpha = 0;
        skill_ui_dotween.Kill();
        Destroy(skill_book.gameObject);
        player_move_permit.MoveGO();
    }
    public void Write(string _TitleText, string _ExplanationText)
    {
        SkillTitleNameTextUI.text = _TitleText;
        SkillExplanationTextUI.text = _ExplanationText;
    }
}
