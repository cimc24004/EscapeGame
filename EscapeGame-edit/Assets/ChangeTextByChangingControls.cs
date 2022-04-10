using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Sirenix.OdinInspector;
using UnityEngine.UI;

public class ChangeTextByChangingControls : SerializedMonoBehaviour
{
    private PlayerInput player_input;
    public Dictionary<string, string> change_by_controls_texts = new Dictionary<string, string>();
    public Text target_text;
    // Start is called before the first frame update
    void Start()
    {
        player_input = GameObject.FindWithTag("GameController").GetComponent<PlayerInput>();
    }

    // Update is called once per frame
    void Update()
    {
        ChangeText();
    }

    public void ChangeText()
    {
        target_text.text = change_by_controls_texts[player_input.currentControlScheme];
    }
}
