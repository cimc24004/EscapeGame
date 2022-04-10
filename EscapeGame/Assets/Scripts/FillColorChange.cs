using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class FillColorChange : MonoBehaviour
{
    Slider SpecialSlider;
    public Image TargetFill;
    public Color32 WannaChangeColor;
    private Color32 InitColor;
    bool once = false;
        // Start is called before the first frame update
    void Start()
    {
        SpecialSlider = this.gameObject.GetComponent<Slider>();
        InitColor = TargetFill.color;
        TargetFill.color = WannaChangeColor;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ColorChange()
    {
        if(SpecialSlider.value == 1 && !once)
        {
            TargetFill.color = WannaChangeColor;
            this.gameObject.GetComponent<AudioSource>().Play();
            once = true;
        }else if(SpecialSlider.value == 0)
        {
            ColorChangeReset();
            once = false;
            
        }
    }

    public void ColorChangeReset()
    {
        TargetFill.color = InitColor;
    }
}
