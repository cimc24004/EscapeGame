using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class ImageChange : MonoBehaviour
{
    public Sprite[] sprites;
    public int MyNumber = 0;
    Image image;
    // Start is called before the first frame update
    void Start()
    {
        image = this.gameObject.GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ImageChangeGo(int sprite_number)
    {
        image.sprite = sprites[sprite_number];
        MyNumber = sprite_number;
    }
}
