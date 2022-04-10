using DG.Tweening;
using UnityEngine;

public static class Utilities {
    public static void MakeTweenerReusable(Tweener tweener, GameObject linkTarget) {
        tweener.Pause().SetAutoKill(false).SetLink(linkTarget);
    }
}