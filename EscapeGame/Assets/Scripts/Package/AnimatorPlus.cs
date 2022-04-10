using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
public static class AnimatorPlus
{
    public static float GetAnimationClipLength(Animator animator, string clipName)
    {
        float clipLength = 0f;

        var rac = animator.runtimeAnimatorController;
        var clips = rac.animationClips.Where(x => x.name == clipName);
        foreach (var clip in clips)
        {
            clipLength = clip.length;
        }
        return clipLength;
    }
}
