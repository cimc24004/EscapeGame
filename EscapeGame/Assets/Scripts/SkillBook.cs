using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using DG.Tweening;
public class SkillBook : MonoBehaviour
{
    private GameObject Player;
    public string GiveSkillName;
    [TextArea]
    public string SkillExplanation;
    public string PlayerAnimName;
    private GameObject GameController;
    private GameControllerScript game_controller_script;
    private SkillBookUI skill_book_UI;
    private PlayerInput player_input;
    private bool CollisionMode;
    public bool SkillGetOnce = false;
    private PlayerSkillManager player_skill_manager;
    private AudioSource audio_source;
    private CanvasGroup canvas_group;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        GameController = GameObject.FindWithTag("GameController");
        game_controller_script = GameController.GetComponent<GameControllerScript>();
        skill_book_UI = game_controller_script.SkillBookUI.GetComponent<SkillBookUI>();
        player_input = GameController.GetComponent<PlayerInput>();
        player_skill_manager = Player.GetComponent<PlayerSkillManager>();
        audio_source = this.gameObject.GetComponent<AudioSource>();
        canvas_group = skill_book_UI.gameObject.GetComponent<CanvasGroup>();
    }

    // Update is called once per frame
    void Update()
    {
        if (CollisionMode)
        {
            if (player_input.currentActionMap["DecideUIAction"].triggered)
            {
                SkillGet();
            }
        }
    }
    public void SkillGet()
    {
        //skill_book_UI.gameObject.SetActive(true);
        skill_book_UI.Init();
        skill_book_UI.Write(GiveSkillName, SkillExplanation);
        skill_book_UI.AnimName = this.PlayerAnimName;
        skill_book_UI.skill_book = this;
        player_skill_manager.SkillAdd(GiveSkillName, true, SkillExplanation, this.PlayerAnimName);
        SkillGetOnce = true;
        canvas_group.DOFade(1, 1).SetEase(Ease.Linear).SetLink(this.gameObject);
        audio_source.Play();
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            CollisionMode = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            CollisionMode = false;
        }
    }
}
