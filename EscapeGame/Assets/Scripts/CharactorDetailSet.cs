using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class CharactorDetailSet : MonoBehaviour
{
    [SerializeField, Multiline(5)]
    public string CharactorDetail;

    GameControllerScript game_controller_script;
    // Start is called before the first frame update
    void Start()
    {
        game_controller_script = GameObject.FindWithTag("GameController").GetComponent<GameControllerScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetDetail()
    {
        if(game_controller_script == null){
            game_controller_script = GameObject.FindWithTag("GameController").GetComponent<GameControllerScript>();
        }
        game_controller_script.CharactorDetailText.text = CharactorDetail;
    }
}
