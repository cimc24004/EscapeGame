using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartButtonEvent : MonoBehaviour
{
    SceneMoveScript scene_move;

    public KeyCode GoKey;

    public bool Onclick = false;
    // Start is called before the first frame update
    void Start()
    {
        scene_move = this.gameObject.GetComponent<SceneMoveScript>();

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(GoKey))
        {
            Display();
        }
    }

    public void OnClickEvent()
    {
        Onclick = true;
    }

    public void Display()
    {

    }
}
