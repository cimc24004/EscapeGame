using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
public class AnimationNameManagerPlayerPro : SerializedMonoBehaviour
{
    public enum MoveAnimationMode{
        Int,
        String
    }
    public string Attack1Name;
    public string Attack2Name;
    public string Attack3Name;
    public string JumpAnimationName;
    public string StoreName;
    public string ClimbUpName;
    public string BlockName;
    public string IdleBlockName;

    public string ParryName;

    public string AttackReleaseName;
    public string ClimbName;
    public MoveAnimationMode move_animation_mode;

    public string MoveAnimationKeyName;

    public string BigAnimationName;

    public string RollAnimationName;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
