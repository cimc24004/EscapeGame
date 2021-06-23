using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneManagerScript : MonoBehaviour
{
    public new List<string> SceneHistroyName;
    public string SceneBeforeHistroyName;
    public string SceneNowName;
    // Start is called before the first frame update
    void Start()
    {
        SceneManager.sceneLoaded += SceneLoaded;
        SceneManager.sceneUnloaded += SceneBefore;
        SceneHistroyName.Add(SceneManager.GetActiveScene().name);
        SceneNowName = SceneManager.GetActiveScene().name;

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneHistroyName.Add(scene.name);
        SceneNowName = scene.name;
    }

    void SceneBefore(Scene scene)
    {
        SceneBeforeHistroyName = scene.name;
    }
}
