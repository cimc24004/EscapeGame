using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightingSoundScript : MonoBehaviour
{
    AudioSource audio_source;
    // Start is called before the first frame update
    void Start()
    {
        audio_source = this.gameObject.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(!audio_source.isPlaying){
            Destroy(this.gameObject);
        }
    }
}
