using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameObjectPlus
{
    public static List<GameObject> FindGameObjectsWithLayerMask(LayerMask layerMask){
        GameObject[] gameObjects = GameObject.FindObjectsOfType<GameObject>();
        List<GameObject> goList = new List<GameObject>();
        foreach(GameObject g in gameObjects){
            if(((1 << g.layer) & layerMask.value) != 0){
                goList.Add(g);
            }
        }
        if(goList.Count == 0){
            return null;
        }
        Debug.Log("golist------Count--------: " + goList.Count);
        Debug.Log("golist---------0-----: " + goList[0]);

        return  goList;
    }
    public static void AllSetActive(GameObject[] gameObjects, bool mode){
        foreach(GameObject g in gameObjects){
            g.SetActive(mode);
        }
    }
}
