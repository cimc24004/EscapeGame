using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class ButtonSelectMine : MonoBehaviour
{
    public bool StartSelect;
    Button my_button;
    Selectable my_selectable;

    // Start is called before the first frame update
    void Start()
    {
        my_button = this.gameObject.GetComponent<Button>();
        my_selectable = this.gameObject.GetComponent<Selectable>();
        if (StartSelect)
        {
            SelectGO();
        }
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void SelectGO()
    {
        if (my_button != null)
        {
            my_button.Select();
        }
        if (my_selectable != null)
        {
            my_selectable.Select();
        }
    }

}
