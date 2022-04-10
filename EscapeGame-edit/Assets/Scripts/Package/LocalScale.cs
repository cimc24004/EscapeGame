using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LocalScale
{
    public static Vector2 SetParentLocalScaleSave(Transform Transform, Vector2 DefaultScale)
    {
        Vector3 lossScale = Transform.lossyScale;
        Vector3 localScale = Transform.localScale;
        return new Vector2(
           localScale.x / lossScale.x * DefaultScale.x,
           localScale.y / lossScale.y * DefaultScale.y
        );
    }
}
