using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class FunctionCountRun
{
    public static void Run(UnityAction action, int count){
        for(int i = 0; i < count; i++){
            action.Invoke();
        }
    }

}
