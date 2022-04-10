using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
public class AllCheckScript : SerializedMonoBehaviour
{
    AudioSource audio_source;
    [Button]
    void EventPlayOneAwakeCheck(){
        foreach(GameObject gameObject in UnityEngine.GameObject.FindObjectsOfType(typeof(GameObject))){
            audio_source = gameObject.GetComponent<AudioSource>();
            if(audio_source != null){
                Debug.Log("---------------");
                if(audio_source.playOnAwake){
                    Debug.Log("PlayOneAwake Object: " + gameObject.name);
                }
            }

        }
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


}
