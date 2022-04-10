using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Sirenix.OdinInspector;
public class EnvironmentController : SerializedMonoBehaviour
{
    public class EnvironmentStatus{

        public CanvasGroup EnvironmentCanvasGroup;
        public AudioClip EnvironmentBGM;
    }
    public enum EnvironmentMode{
        None,
        SnowAndWind
    }
    public EnvironmentMode environment_mode;
    [HideIf("environment_mode", EnvironmentMode.None)]
    public EnvironmentStatus environment_status;

    GameObject EnvironmentBGMObject;
    AudioSource EnvironmentBGMSource;
    // Start is called before the first frame update
    void Start()
    {
        EnvironmentBGMObject = GameObject.FindWithTag("EnvironmentsBGM");
        if(EnvironmentBGMObject != null){
            EnvironmentBGMSource = EnvironmentBGMObject.GetComponent<AudioSource>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(EnvironmentBGMObject != null && EnvironmentBGMSource != null){
        }
    }

    public void EnvironmentImageAlphaChange(float target_alpha){
        environment_status.EnvironmentCanvasGroup.alpha = target_alpha;
    }
}
