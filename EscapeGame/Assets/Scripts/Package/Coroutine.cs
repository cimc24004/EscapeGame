using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Sirenix.OdinInspector;
using System;
using UnityEngine.UI;

public static class Coroutine
{

  public static IEnumerator WaitByTime(float WaitForSeconds, Action action){
    yield return new WaitForSeconds(WaitForSeconds);
    action.Invoke();
  }

  public static IEnumerator WaitByFlame(int FlameCount, Action action){
    for(int i = 0; i < FlameCount; i++){
      yield return null;
    }
    action.Invoke();
  }
}