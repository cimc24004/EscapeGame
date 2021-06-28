using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PositionToVector2
{
    public static Vector2 PositionChange(Vector3 Transform)
    {
        return new Vector2(Transform.x, Transform.y);
    }
}
