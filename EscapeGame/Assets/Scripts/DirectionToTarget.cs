using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class DirectionToTarget
{
    public static float Aim(GameObject rotationObject, GameObject targetObject){
        Vector3 posDif = targetObject.transform.position - rotationObject.transform.position;
        float angle = Mathf.Atan2(posDif.y, posDif.x) * Mathf.Rad2Deg;
        return angle;
    }
}
