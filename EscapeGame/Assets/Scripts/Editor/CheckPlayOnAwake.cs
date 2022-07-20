using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
public class CheckPlayOnAwake : EditorWindow
{
    [MenuItem("Tools/PlayOnAwakeになっているオブジェクトを取得")]
    static void Create()
    {
        AudioSource[] obj = GameObject.FindObjectsOfType<AudioSource>();
        foreach(AudioSource a in obj)
        {
            if (a.playOnAwake)
            {
                Debug.Log($"{a.gameObject.name}はPlay On Awakeが有効です。");
            }
        }
    }

}
