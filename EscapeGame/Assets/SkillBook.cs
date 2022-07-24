using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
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
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        GameController = GameObject.FindWithTag("GameController");
        game_controller_script = GameController.GetComponent<GameControllerScript>();
        skill_book_UI = game_controller_script.SkillBookUI.GetComponent<SkillBookUI>();
        player_input = GameController.GetComponent<PlayerInput>();
    }

    // Update is called once per frame
    void Update()
    {
        if (CollisionMode)
        {
            Debug.Log("Atatteru");
            if (player_input.currentActionMap["DecideUIAction"].triggered)
            {
                Debug.Log("Triggered");

                SkillGet();
            }
        }
    }
    public void SkillGet()
    {
        skill_book_UI.gameObject.SetActive(true);
        skill_book_UI.Write(GiveSkillName, SkillExplanation);
        skill_book_UI.AnimName = this.PlayerAnimName;
        SkillGetOnce = true;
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
