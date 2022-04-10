using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
[ExecuteAlways]
public class SoundsController : SerializedMonoBehaviour
{
    [ShowInInspector]
    [SerializeField]
    public Dictionary<string, AudioClip> audios;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
