using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public class MakeT<T> : MonoBehaviour
{
    T DefaultT;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void ChangeValue(ref T target_value, T ChangeValue){
        target_value = ChangeValue;
    }
    public IEnumerator ChangeValueByTime(T ChangeValue, float time,Action<T> callback){
        yield return new WaitForSeconds(time);
        // target_value = ChangeValue;
        
        callback?.Invoke(ChangeValue);
    }

    public IEnumerator ChangeValueByFlame(T ChangeValue, int flameCount, Action<T> callback){
        for(int i = 0; i < flameCount; i++){
            yield return null;
        }
        // target_value = ChangeValue;
        callback?.Invoke(ChangeValue);
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
public class CoroutineCustomize : MonoBehaviour{
    public IEnumerator CallBackTime(float time, Action callBack){
        yield return new WaitForSeconds(time);
        callBack();
    }
}