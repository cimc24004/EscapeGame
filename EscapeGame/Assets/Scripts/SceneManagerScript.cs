using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Sirenix.OdinInspector;
public class SceneManagerScript : SerializedMonoBehaviour
{
    public class SavedPlace{
        public string SceneName;
        public string SavePlaceName;
    }
    public List<string> SceneHistroyName = new List<string>();
    public string SceneBeforeHistroyName;
    public string SceneNowName;
    public string TargetMoveVectorObjectName; //どこの場所でテレポートするか
    public SavedPlace BeforeSavedPlaceName; //どこでセーブをしたか
    private GameObject Player;

    private GameObject DontDestroyOnLoad;
    // Start is called before the first frame update
    void Start()
    {
        SceneManager.sceneLoaded += SceneLoaded;
        SceneManager.sceneUnloaded += SceneBefore;
        SceneHistroyName.Add(SceneManager.GetActiveScene().name);
        SceneNowName = SceneManager.GetActiveScene().name;
        Player = GameObject.FindWithTag("Player");
        DontDestroyOnLoad = GameObject.FindWithTag("DontDestroyOnLoad");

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
        if(Player != null && DontDestroyOnLoad != null)
        {
            if (Player.transform.parent.gameObject == DontDestroyOnLoad)
            {

            }
            else
            {
                if (Player.transform.parent.tag == "MoveFloor")
                {
                    GroundCheckScript ground_check_script = Player.transform.Find("GroundCheck").GetComponent<GroundCheckScript>();
                    ground_check_script.PermitParentMode = false;
                }
            }
        }

    }
}
