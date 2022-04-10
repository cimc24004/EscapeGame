using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Sirenix.OdinInspector;
public class MovieEvent : SerializedMonoBehaviour
{

    public Dictionary<GameObject, Transform> BordersMove = new Dictionary<GameObject, Transform>();
    public Dictionary<GameObject, Vector2> BordersDefault = new Dictionary<GameObject, Vector2>();
    private GameControllerScript game_controller_script;
    private GameObject HPBars;
    private GameObject SteminaBars;
    // Start is called before the first frame update
    void Start()
    {
        game_controller_script = GameObject.FindWithTag("GameController").GetComponent<GameControllerScript>();
        HPBars = game_controller_script.HPbars;
        SteminaBars = game_controller_script.SteminaBars;
        foreach(KeyValuePair<GameObject, Transform> border_key_value in BordersMove){
            BordersDefault.Add(border_key_value.Key.gameObject, border_key_value.Key.gameObject.transform.position);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    [Button]
    public void MovieBorderOn(bool display){
        if(display == true){
            HPBars.SetActive(false);
            SteminaBars.SetActive(false);
            foreach(KeyValuePair<GameObject, Transform> border_key_value in BordersMove){
                border_key_value.Key.gameObject.transform.DOMoveY(border_key_value.Value.position.y, 1).SetEase(Ease.Linear).SetLink(this.gameObject);
            }
            // Border_1.gameObject.transform.DOMoveY(Border_1_Transform.position.y, 1);
            // Border_2.gameObject.transform.DOMoveY(Border_2_Transform.position.y, 1);

        }else{

            foreach(KeyValuePair<GameObject, Vector2> border_key_value in BordersDefault){
                border_key_value.Key.gameObject.transform.DOMoveY(border_key_value.Value.y, 1).SetEase(Ease.Linear).SetLink(this.gameObject).OnComplete(() => {
                    HPBars.SetActive(true);
                    SteminaBars.SetActive(true);
                });
            }
        }
    }
}
